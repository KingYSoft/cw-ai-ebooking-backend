using SjcEBooking.Application.Booking.Ocr;
using Abp.Dependency;
using Abp.Domain.Uow;
using Castle.Core.Logging;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Sequence;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace SjcEBooking.Application.Booking.EmailImport
{
    public class EmailBookingImporter : ITransientDependency
    {
        private readonly IRepositoryService repositories;
        private readonly ISequenceService sequence;
        private readonly IUnitOfWorkManager unitOfWork;

        public ILogger Logger { get; set; } = NullLogger.Instance;

        public EmailBookingImporter(IRepositoryService repositories, ISequenceService sequence, IUnitOfWorkManager unitOfWork)
        {
            this.repositories = repositories;
            this.sequence = sequence;
            this.unitOfWork = unitOfWork;
        }

        public async Task ImportAsync(string connectionString)
        {
            var candidates = new List<(int EmailId, int ExtractionId, BookingOcrPayload Payload)>();
            await using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await using var command = connection.CreateCommand();
                command.CommandText = "SELECT email_id, id, json_payload FROM dbo.booking_extraction ORDER BY email_id, id DESC";
                await using var reader = await command.ExecuteReaderAsync();
                int? currentId = null;
                var selector = new EmailBookingCandidateSelector();
                void FinishEmail()
                {
                    if (!currentId.HasValue) return;
                    if (selector.ExtractionId.HasValue)
                        candidates.Add((currentId.Value, selector.ExtractionId.Value, selector.Payload));
                    else
                        Logger.Warn($"No valid booking JSON for email {currentId}.");
                }
                while (await reader.ReadAsync())
                {
                    if (reader.IsDBNull(0))
                    {
                        Logger.Warn($"Email booking extraction {reader.GetInt32(1)} has no email_id.");
                        continue;
                    }
                    var emailId = reader.GetInt32(0);
                    if (currentId != emailId)
                    {
                        FinishEmail();
                        currentId = emailId;
                        selector = new EmailBookingCandidateSelector();
                    }
                    if (!reader.IsDBNull(2))
                        selector.Consider(reader.GetInt32(1), reader.GetString(2));
                }
                FinishEmail();
            }

            foreach (var item in candidates)
            {
                try
                {
                    using var uow = unitOfWork.Begin(new UnitOfWorkOptions
                    {
                        Scope = TransactionScopeOption.RequiresNew,
                        IsTransactional = true,
                        IsolationLevel = IsolationLevel.ReadCommitted
                    });
                    if (await repositories.EbookingBkgBookingRepository.GetAll().AnyAsync(x => x.source_email_id == item.EmailId))
                    {
                        await uow.CompleteAsync();
                        continue;
                    }

                    await item.Payload.PopulatePackageDescriptionsAsync(repositories);
                    var booking = item.Payload.Booking;
                    booking.pk = Guid.NewGuid().ToString();
                    booking.source_email_id = item.EmailId;
                    booking.bkg_consign_no = await sequence.GenerateAsync("BKG");
                    booking.bkg_status = "Draft";
                    await repositories.EbookingBkgBookingRepository.InsertAndGetIdAsync(booking);
                    await InsertAddressAsync(booking.pk, "SHIPPER", item.Payload.ShipperName);
                    await InsertAddressAsync(booking.pk, "CONSIGNEE", item.Payload.ConsigneeName);
                    if (item.Payload.NotifyParty != null)
                    {
                        var notify = item.Payload.NotifyParty;
                        notify.pk = Guid.NewGuid().ToString();
                        notify.add_is_active = 1;
                        notify.add_parent_id = booking.pk;
                        notify.add_parent_table_code = "EBOOKING_BKG";
                        notify.add_address_type = "NOTIFY_PARTY";
                        await repositories.AddJobAddressRepository.InsertAsync(notify);
                    }
                    foreach (var row in item.Payload.Packings)
                    {
                        row.pk = Guid.NewGuid().ToString();
                        row.pac_bkg = booking.pk;
                        row.pac_is_active = 1;
                        await repositories.PacJobPackingRepository.InsertAsync(row);
                    }
                    await uow.CompleteAsync();
                    Logger.Info($"Email booking imported. EmailId={item.EmailId}, ExtractionId={item.ExtractionId}, BookingNo={booking.bkg_consign_no}");
                }
                catch (Exception ex)
                {
                    Logger.Error($"Email booking import failed. EmailId={item.EmailId}, ExtractionId={item.ExtractionId}", ex);
                }
            }
        }

        private async Task InsertAddressAsync(string bookingPk, string type, string companyName)
        {
            if (string.IsNullOrWhiteSpace(companyName)) return;
            var matches = await (from header in repositories.OrgHeaderRepository.GetAllReadonly()
                                 join address in repositories.OrgAddressRepository.GetAllReadonly() on header.pk equals address.org_header
                                 where header.org_is_active == 1 && header.org_full_name == companyName
                                     && address.is_active == 1 && address.address_type == "OFC" && address.code != null && address.code != ""
                                 select new { Address = address, CompanyName = header.org_full_name }).Take(2).ToListAsync();
            if (matches.Count != 1) return;
            var match = matches[0].Address;
            await repositories.AddJobAddressRepository.InsertAsync(new ADD_JOB_ADDRESS
            {
                pk = Guid.NewGuid().ToString(),
                add_is_active = 1,
                add_parent_id = bookingPk,
                add_parent_table_code = "EBOOKING_BKG",
                add_address_type = type,
                add_address = match.pk,
                add_address_code = match.code,
                add_address_short_code = match.short_code,
                add_address_name = matches[0].CompanyName,
                add_address1 = match.address1,
                add_address2 = match.address2,
                add_address3 = match.address3,
                add_city = match.city,
                add_state = match.state,
                add_postal_code = match.postal_code,
                add_country_code = match.country_code,
                add_phone = match.phone,
                add_mobile = match.mobile,
                add_port_code = match.port_code,
                add_fax = match.fax,
                add_email = match.email
            });
        }
    }
}
