using Abp.Domain.Uow;
using Facade;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Booking.Dto;
using SjcEBooking.Application.Booking.helpers;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace SjcEBooking.Application.Booking
{
    public partial class BookingApplication
    {
        public async Task<BookingSubmitOutput> RequestModification(BookingRequestModificationInput input)
        {
            if (input == null || input.Id <= 0 || string.IsNullOrWhiteSpace(input.pk))
                throw new AppException("Booking id and pk are required.");

            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            using var uow = BeginBookingTransaction();
            var ebooking = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == input.Id && x.pk == input.pk
                    && x.bkg_org_header_pk == orgHeaderPk && x.bkg_is_cancelled == 0);
            if (ebooking == null)
                throw new AppException("Booking does not exist or access denied.");

            var linked = await GetLinkedSjcBooking(ebooking);
            if (linked == null)
                throw new AppException("The booking has not been synchronized to SJC.");
            if (ebooking.bkg_is_forward_registered != 0 || linked.bkg_is_forward_registered != 0)
                throw new AppException("Bookings converted to Shipment cannot request modification.");
            if (linked.bkg_is_cancelled != 0 || !CanRequestModification(ebooking.bkg_status)
                || !CanRequestModification(linked.bkg_status))
                throw new AppException("Only submitted or processing bookings can request modification.");

            ebooking.bkg_status = "Pending Approve";
            await _repositoryService.EbookingBkgBookingRepository.UpdateAsync(ebooking);
            var eventTime = DateTime.UtcNow;
            await _repositoryService.JobLogsRepository.InsertAsync(new JOB_LOGS
            {
                pk = Guid.NewGuid().ToString(),
                parent_table = "EBOOKING",
                related_key = ebooking.pk,
                event_code = "EBOOKING_REQUEST_MODIFICATION",
                event_name = "Request for Modification",
                event_time = eventTime,
                posted_time = eventTime,
                reference = ebooking.bkg_consign_no,
                event_details = $"eBooking {ebooking.bkg_consign_no} requested modification approval.",
                create_user = AbpSession.UserId?.ToString(),
            });
            await uow.CompleteAsync();
            return new BookingSubmitOutput
            {
                Id = ebooking.Id,
                pk = ebooking.pk,
                bkg_consign_no = ebooking.bkg_consign_no,
                bkg_status = "Pending Approve",
                active_status = GetActiveStatus("Pending Approve"),
            };
        }

        private static bool IsBookingStatus(string status, string expected) =>
            string.Equals(status?.Trim(), expected, StringComparison.OrdinalIgnoreCase);

        private static bool CanRequestModification(string status) =>
            IsBookingStatus(status, "Submit") || IsBookingStatus(status, "Accept");

        private IUnitOfWorkCompleteHandle BeginBookingTransaction() =>
            UnitOfWorkManager.Begin(new UnitOfWorkOptions
            {
                Scope = TransactionScopeOption.RequiresNew,
                IsTransactional = true,
                IsolationLevel = IsolationLevel.Serializable,
            });

        private async Task<BKG_BOOKING> GetLinkedSjcBooking(EBOOKING_BKG_BOOKING ebooking)
        {
            var linked = await _repositoryService.BkgBookingRepository.GetAll()
                .Where(x => x.bkg_is_ebooking == 1 && x.bkg_ebooking_number == ebooking.bkg_consign_no)
                .Take(2).ToListAsync();
            if (linked.Count > 1)
                throw new AppException("Multiple SJC bookings are linked to this eBooking.");
            return linked.SingleOrDefault();
        }

        private async Task EnsureBookingNotConverted(EBOOKING_BKG_BOOKING ebooking)
        {
            var linked = await GetLinkedSjcBooking(ebooking);
            if (ebooking.bkg_is_forward_registered != 0
                || linked != null && linked.bkg_is_forward_registered != 0)
                throw new AppException("Booking details cannot be changed after conversion to Shipment.");
            if (linked != null && (linked.bkg_is_cancelled != 0
                || !IsBookingStatus(linked.bkg_status, "Draft")
                    && !IsBookingStatus(linked.bkg_status, "Submit")
                    && !(IsBookingStatus(ebooking.bkg_status, "Draft")
                        && IsBookingStatus(linked.bkg_status, "Accept"))))
                throw new AppException("The SJC booking cannot be edited. Request for Modification first.");
        }

        private async Task MarkBookingSubmitted(EBOOKING_BKG_BOOKING ebooking, string orgHeaderPk)
        {
            var linked = _repositoryService.BkgBookingRepository.GetAllReadonly()
                .Where(x => x.bkg_is_ebooking == 1 && x.bkg_ebooking_number == ebooking.bkg_consign_no);
            // Recheck in the UPDATE so an SJC conversion/acceptance during HTTP import cannot be overwritten.
            var updated = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                .Where(x => x.Id == ebooking.Id && x.pk == ebooking.pk
                    && x.bkg_org_header_pk == orgHeaderPk && x.bkg_is_cancelled == 0
                    && x.bkg_is_forward_registered == 0
                    && (x.bkg_status.Trim().ToUpper() == "DRAFT" || x.bkg_status.Trim().ToUpper() == "SUBMIT")
                    && linked.Count() == 1
                    && linked.Any(b => b.bkg_is_cancelled == 0 && b.bkg_is_forward_registered == 0
                        && (b.bkg_status.Trim().ToUpper() == "DRAFT" || b.bkg_status.Trim().ToUpper() == "SUBMIT")))
                .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.bkg_status, "Submit"));
            if (updated != 1)
                throw new AppException("The booking changed in SJC during submission. Reload the booking before continuing.");
        }

        private async Task SaveSiDocData(EBOOKING_BKG_BOOKING ebooking, JobDocDataCreateUpdateDtoInput input)
        {
            if (input == null)
                return;
            var docData = await _repositoryService.EbookingJobDocDataRepository.GetAll()
                .FirstOrDefaultAsync(x => x.parent_table == "EBOOKING" && x.related_key == ebooking.pk);
            if (docData == null)
                return;
            BookingSiEditableDocDataHelper.Apply(docData, input);
            await _repositoryService.EbookingJobDocDataRepository.UpdateAsync(docData);
        }
    }
}
