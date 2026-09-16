using Abp.Application.Services.Dto;
using Facade.AutoMapper;
using Facade;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Booking.Dto;
using SjcEBooking.Application.Common;
using SjcEBooking.Application.Common.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.AppCombobox;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using SjcEBooking.DomainService.Sequence;
using SjcEBooking.DomainService.Share.App;
using Dapper;
using Abp.BackgroundJobs;
using SjcEBooking.Application.Booking.Job;

namespace SjcEBooking.Application.Booking
{
    public class BookingApplication : SjcEBookingApplicationBase, IBookingApplication
    {
        private static readonly HashSet<string> BookingAllowedKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            "id",
            "pk",
            "bkg_consign_no",
            "bkg_booking_reference",
            "bkg_transport_mode",
            "bkg_shipment_status",
            "bkg_phase",
            "bkg_origin",
            "bkg_destination",
            "bkg_etd",
            "bkg_eta",
            "bkg_cargo_ready",
            "bkg_po_number",
            "bkg_so_number",
        };

        private readonly IRepositoryService _repositoryService;
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        private readonly ISessionManager _sessionManager;
        private readonly ISequenceService _sequenceService;
        private readonly FreightBookingImportClient _freightBookingImportClient;
        private readonly IAppComboboxService _appComboboxService;
        private readonly IBackgroundJobManager _backgroundJobManager;

        public BookingApplication(
            IRepositoryService repositoryService,
            ISessionManager sessionManager,
            ISequenceService sequenceService,
            IAppSqlServerRepository appSqlServerRepository,
            FreightBookingImportClient freightBookingImportClient,
            IAppComboboxService appComboboxService,
            IBackgroundJobManager backgroundJobManager)
        {
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
            _sequenceService = sequenceService;
            _appSqlServerRepository = appSqlServerRepository;
            _freightBookingImportClient = freightBookingImportClient;
            _appComboboxService = appComboboxService;
            _backgroundJobManager = backgroundJobManager;
        }

        public static IQueryable<EBOOKING_BKG_BOOKING> ApplyBookings(
            IQueryable<EBOOKING_BKG_BOOKING> query,
            BookingQueryPageInput input,
            string orgHeaderPk)
        {
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                return query.Where(x => false);
            }

            input ??= new BookingQueryPageInput();
            input.filters ??= new List<BookingQueryPageInputDto>();

            var filters = input.filters.Select(x => new QueryFilterDto
            {
                key = x.key,
                op = x.op,
                val = x.val,
                start = x.start,
                end = x.end,
            }).ToList();

            return query
                .Where(x => x.bkg_org_header_pk == orgHeaderPk && x.bkg_is_cancelled == 0)
                .ApplyFilters(filters, BookingAllowedKeys);
        }

        public async Task<BookingQueryPageOutput> QueryPage(BookingQueryPageInput input)
        {
            input ??= new BookingQueryPageInput();
            var orgHeaderPk = await GetRequiredOrgHeaderPkForQueryPage();
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                return new BookingQueryPageOutput(0, new List<EbookingBkgBookingDtoOutput>());
            }

            var query = _repositoryService.EbookingBkgBookingRepository.GetAllReadonly();
            query = ApplyBookings(query, input, orgHeaderPk);

            var totalCount = await query.CountAsync();
            query = !string.IsNullOrWhiteSpace(input.Sorting) &&
                    input.Sorting.Contains("ASC", StringComparison.OrdinalIgnoreCase)
                ? query.OrderBy(x => x.Id)
                : query.OrderByDescending(x => x.Id);

            var items = await query.Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();
            var dtos = ObjectMapper.Map<List<EbookingBkgBookingDtoOutput>>(items);
            return new BookingQueryPageOutput(totalCount, dtos);
        }

        public async Task<BookingDetailOutput> Detail(string pk)
        {
            if (string.IsNullOrWhiteSpace(pk))
            {
                throw new AppException(L("RecordNotFound"));
            }

            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            var entity = await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x =>
                    x.pk == pk &&
                    x.bkg_org_header_pk == orgHeaderPk &&
                    x.bkg_is_cancelled == 0);

            if (entity == null)
            {
                throw new AppException(L("RecordNotFound"));
            }
            var output = ObjectMapper.Map<BookingDetailOutput>(entity);
            output.active_status = GetActiveStatus(entity.bkg_status);
            var docData = await _repositoryService.EbookingJobDocDataRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.parent_table == "EBOOKING" && x.related_key == entity.pk);
            if (docData != null)
            {
                output.doc_data = ObjectMapper.Map<JobDocDataDtoOutput>(docData);
            }
            var items = await _repositoryService.PacJobPackingRepository.GetAllReadonly()
               .Where(x => x.pac_bkg == entity.pk)
               .OrderBy(x => x.Id)
               .ToListAsync();
            output.pac_list = ObjectMapper.Map<List<PacJobPackingDtoOutput>>(items);

            var addrs = new List<AddJobAddressDtoOutput>();
            var mmSql = @"
SELECT t.*
FROM add_job_address t
where 1 = 1
    AND t.add_is_active = 1
    AND t.add_parent_table_code ='EBOOKING_BKG'
    AND t.add_parent_id = @pk;
";
            var dp2 = new Dapper.DynamicParameters();
            dp2.Add("pk", entity.pk);
            using (var multi = await _appSqlServerRepository.QueryMultipleAsync(mmSql, dp2))
            {
                var _list1 = await multi.ReadAsync<AddJobAddressDtoOutput>();

                addrs = _list1.AsList();
            }
            if (addrs.Any(a => a.add_address_type == "SHIPPER"))
            {
                output.shipper = addrs.FirstOrDefault(a => a.add_parent_id == entity.pk
                    && a.add_parent_table_code == "EBOOKING_BKG"
                    && a.add_address_type == "SHIPPER");
            }
            if (addrs.Any(a => a.add_address_type == "CONSIGNEE"))
            {
                output.consignee = addrs.FirstOrDefault(a => a.add_parent_id == entity.pk
                    && a.add_parent_table_code == "EBOOKING_BKG"
                    && a.add_address_type == "CONSIGNEE");
            }
            if (addrs.Any(a => a.add_address_type == "NOTIFY_PARTY"))
            {
                output.notify_party = addrs.FirstOrDefault(a => a.add_parent_id == entity.pk
                    && a.add_parent_table_code == "EBOOKING_BKG"
                    && a.add_address_type == "NOTIFY_PARTY");
            }
            if (addrs.Any(a => a.add_address_type == "NOTIFY_PARTY2"))
            {
                output.notify_party2 = addrs.FirstOrDefault(a => a.add_parent_id == entity.pk
                    && a.add_parent_table_code == "EBOOKING_BKG"
                    && a.add_address_type == "NOTIFY_PARTY2");
            }
            if (addrs.Any(a => a.add_address_type == "PICKUP"))
            {
                output.pickup = addrs.FirstOrDefault(a => a.add_parent_id == entity.pk
                    && a.add_parent_table_code == "EBOOKING_BKG"
                    && a.add_address_type == "PICKUP");
            }

            return output;
        }

        private static string GetActiveStatus(string status)
        {
            return status?.Trim() switch
            {
                "Draft" => "Saved",
                "Submit" => "Request for Approve",
                "Accept" => "Approved",
                "Release" => "Booking Released",
                "SI_Submit" => "SI Submitted",
                "Booking Completed" => "Booking Completed",
                "Cancel" => "Cancel",
                _ => "Saved",
            };
        }

        public async Task<BookingSaveOutput> Save(BookingSaveInput input)
        {
            input ??= new BookingSaveInput();
            input.pac_list ??= new List<PacJobPackingCreateUpdateDtoInput>();
            input.shipper ??= new AddJobAddressCreateUpdateDtoInput();
            input.consignee ??= new AddJobAddressCreateUpdateDtoInput();
            input.notify_party ??= new AddJobAddressCreateUpdateDtoInput();
            input.notify_party2 ??= new AddJobAddressCreateUpdateDtoInput();
            input.pickup ??= new AddJobAddressCreateUpdateDtoInput();

            var session = await _sessionManager.UserSession();
            var orgHeaderPk = await GetRequiredOrgHeaderPk();

            if (input.bkg_transport_mode == "SEA" && input.bkg_packing_mode == "FCL")
            {
                if (!input.pac_list.Any())
                {
                    throw new AppException("Container list not null.");
                }
                if (input.pac_list.Any(a => string.IsNullOrWhiteSpace(a.pac_container_type)))
                {
                    throw new AppException("Container Type is not null.");
                }
                if (input.pac_list.Any(a => !a.pac_container_count.HasValue))
                {
                    throw new AppException("Container Count is incorrect.");
                }
                if (input.pac_list.Any(a => !IsTestInt(a.pac_container_count?.ToString())))
                {
                    throw new AppException("Container Count is incorrect.");
                }
            }
            else
            {
                if (!input.pac_list.Any())
                {
                    throw new AppException("Loose list not null.");
                }
                if (input.pac_list.Any(a => !IsTestInt(a.pac_package_count?.ToString())))
                {
                    throw new AppException("No of Package is incorrect.");
                }
                if (input.pac_list.Any(a => string.IsNullOrWhiteSpace(a.pac_pack_type)))
                {
                    throw new AppException("Package Type is not null.");
                }
            }

            EBOOKING_BKG_BOOKING entity;
            if (input.Id > 0)
            {
                entity = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                    .FirstOrDefaultAsync(x =>
                        x.Id == input.Id &&
                        x.bkg_org_header_pk == orgHeaderPk &&
                        x.bkg_is_cancelled == 0);

                if (entity == null)
                {
                    throw new AppException(L("RecordNotFound"));
                }

                // 更新字段，确保基础字段和隔离字段不被输入覆盖。
                entity = ObjectMapper.Map(input, entity, opt =>
                {
                    opt.ForMember(d => d.Id, opt => opt.Ignore())
                        .ForMember(d => d.pk, opt => opt.Ignore())
                        .ForMember(d => d.bkg_consign_no, opt => opt.Ignore())
                        .ForMember(d => d.bkg_org_header_pk, opt => opt.Ignore())
                        .ForMember(d => d.bkg_is_cancelled, opt => opt.Ignore())
                        .ForMember(d => d.bkg_status, opt => opt.Ignore())
                        .ForMember(d => d.create_user, opt => opt.Ignore())
                        .ForMember(d => d.CreatorUserId, opt => opt.Ignore())
                        .ForMember(d => d.CreationTime, opt => opt.Ignore())
                        .ForMember(d => d.LastModifierUserId, opt => opt.Ignore())
                        .ForMember(d => d.LastModificationTime, opt => opt.Ignore());
                });
                if (!string.IsNullOrWhiteSpace(input.shipper.add_address_code))
                {
                    var ss = _repositoryService.OrgHeaderRepository.GetAllReadonly()
                        .Where(x => x.org_code == input.shipper.add_address_code)
                        .FirstOrDefault();
                    if (ss != null)
                    {
                        entity.bkg_shipper_org_header_pk = ss.pk;
                    }
                }
                if (!string.IsNullOrWhiteSpace(input.consignee.add_address_code))
                {
                    var ss = _repositoryService.OrgHeaderRepository.GetAllReadonly()
                        .Where(x => x.org_code == input.consignee.add_address_code)
                        .FirstOrDefault();
                    if (ss != null)
                    {
                        entity.bkg_consignee_org_header_pk = ss.pk;
                    }
                }
                if (session.role_type == "AGENT")
                {
                    entity.bkg_agent_org_header_pk = orgHeaderPk;
                }
                await _repositoryService.EbookingBkgBookingRepository.UpdateAsync(entity);
            }
            else
            {
                input.Id = 0;
                entity = ObjectMapper.Map<EBOOKING_BKG_BOOKING>(input);
                entity.Id = 0;
                entity.pk = Guid.NewGuid().ToString();
                entity.bkg_org_header_pk = orgHeaderPk;
                entity.bkg_is_cancelled = 0;
                entity.bkg_consign_no = await _sequenceService.GenerateAsync("BKG");
                entity.bkg_status = "Draft";


                if (!string.IsNullOrWhiteSpace(input.shipper.add_address_code))
                {
                    var ss = _repositoryService.OrgHeaderRepository.GetAllReadonly()
                        .Where(x => x.org_code == input.shipper.add_address_code)
                        .FirstOrDefault();
                    if (ss != null)
                    {
                        entity.bkg_shipper_org_header_pk = ss.pk;
                    }
                }
                if (!string.IsNullOrWhiteSpace(input.consignee.add_address_code))
                {
                    var ss = _repositoryService.OrgHeaderRepository.GetAllReadonly()
                        .Where(x => x.org_code == input.consignee.add_address_code)
                        .FirstOrDefault();
                    if (ss != null)
                    {
                        entity.bkg_consignee_org_header_pk = ss.pk;
                    }
                }
                if (session.role_type == "AGENT")
                {
                    entity.bkg_agent_org_header_pk = orgHeaderPk;
                }

                entity.Id = await _repositoryService.EbookingBkgBookingRepository.InsertAndGetIdAsync(entity);
            }

            await _repositoryService.PacJobPackingRepository.DeleteAsync(x =>
                           x.pac_bkg == entity.pk);

            foreach (var item in input.pac_list)
            {
                var childEntity = ObjectMapper.Map<PAC_JOB_PACKING>(item);
                childEntity.Id = 0;
                childEntity.pk = Guid.NewGuid().ToString();
                childEntity.pac_bkg = entity.pk;
                childEntity.pac_is_active = 1;
                await _repositoryService.PacJobPackingRepository.InsertAsync(childEntity);
            }
            #region  JOB ADDRESS
            {
                await _appSqlServerRepository.ExecuteAsync(@"
DELETE FROM add_job_address
WHERE add_parent_id = @pk
  AND add_parent_table_code = 'EBOOKING_BKG'
  AND add_address_type IN ('SHIPPER', 'CONSIGNEE', 'PICKUP', 'NOTIFY_PARTY', 'NOTIFY_PARTY2')
", new { pk = entity.pk });

                async Task SaveAddressRecord(string parentId, AddJobAddressCreateUpdateDtoInput addJobInput, string addressType)
                {
                    if (string.IsNullOrWhiteSpace(addJobInput.add_address_name)
                            && string.IsNullOrWhiteSpace(addJobInput.add_address1)
                            && string.IsNullOrWhiteSpace(addJobInput.add_address2)
                            && string.IsNullOrWhiteSpace(addJobInput.add_address3))
                    {
                        return;
                    }

                    addJobInput.Id = 0;
                    var addressEntity = ObjectMapper.Map<ADD_JOB_ADDRESS>(addJobInput);
                    addressEntity.add_address_type = addressType;
                    addressEntity.add_is_active = 1;
                    addressEntity.add_parent_id = parentId;
                    addressEntity.add_parent_table_code = "EBOOKING_BKG";
                    addressEntity.add_country_code = NormalizeInput(addJobInput.add_country_code)?.ToUpperInvariant();
                    await _repositoryService.AddJobAddressRepository.InsertAndGetIdAsync(addressEntity);
                }
                // shipper
                if (!string.IsNullOrWhiteSpace(input.shipper.add_address_name))
                {
                    await SaveAddressRecord(entity.pk, input.shipper, "SHIPPER");
                }
                // consignee
                if (!string.IsNullOrWhiteSpace(input.consignee.add_address_name))
                {
                    await SaveAddressRecord(entity.pk, input.consignee, "CONSIGNEE");
                }
                // notify_party
                if (!string.IsNullOrWhiteSpace(input.notify_party.add_address_name))
                {
                    await SaveAddressRecord(entity.pk, input.notify_party, "NOTIFY_PARTY");
                }
                // 第二份 Notify Party 独立保存，避免覆盖第一份地址记录。
                if (!string.IsNullOrWhiteSpace(input.notify_party2.add_address_name))
                {
                    await SaveAddressRecord(entity.pk, input.notify_party2, "NOTIFY_PARTY2");
                }
                // pickup
                if (!string.IsNullOrWhiteSpace(input.pickup.add_address_name))
                {
                    await SaveAddressRecord(entity.pk, input.pickup, "PICKUP");
                }
            }
            #endregion

            return new BookingSaveOutput
            {
                Id = entity.Id,
                pk = entity.pk,
                bkg_consign_no = entity.bkg_consign_no,
            };
        }

        /// <summary>
        /// 复制现有 eBooking 为新的 Draft 单据。
        /// </summary>
        public async Task<BookingSaveOutput> Copy(BookingCopyInput input)
        {
            if (string.IsNullOrWhiteSpace(input?.pk))
            {
                throw new AppException("Source booking pk is required.");
            }

            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            var source = await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == input.pk && x.bkg_org_header_pk == orgHeaderPk);
            if (source == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            var copy = ObjectMapper.Map<BookingSaveInput>(source);
            copy.Id = 0;
            copy.pk = null;
            copy.bkg_is_forward_registered = 0;

            var sourcePackings = await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                .Where(x => x.pac_bkg == source.pk && x.pac_is_active == 1)
                .ToListAsync();
            copy.pac_list = ObjectMapper.Map<List<PacJobPackingCreateUpdateDtoInput>>(sourcePackings);
            foreach (var packing in copy.pac_list)
            {
                packing.Id = 0;
                packing.pk = null;
            }

            var sourceAddresses = await _repositoryService.AddJobAddressRepository.GetAllReadonly()
                .Where(x => x.add_parent_id == source.pk && x.add_parent_table_code == "EBOOKING_BKG" && x.add_is_active == 1)
                .ToListAsync();
            copy.shipper = MapAddress(sourceAddresses, "SHIPPER");
            copy.consignee = MapAddress(sourceAddresses, "CONSIGNEE");
            copy.notify_party = MapAddress(sourceAddresses, "NOTIFY_PARTY");
            copy.notify_party2 = MapAddress(sourceAddresses, "NOTIFY_PARTY2");
            copy.pickup = MapAddress(sourceAddresses, "PICKUP");

            return await Save(copy);
        }

        /// <summary>
        /// 查询 eBooking 的 Submit 与 SI Submit 状态日志。
        /// </summary>
        public async Task<List<BookingStatusLogOutput>> QueryStatusLogs(string pk)
        {
            if (string.IsNullOrWhiteSpace(pk))
            {
                throw new AppException("Booking pk is required.");
            }

            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            var booking = await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == pk && x.bkg_org_header_pk == orgHeaderPk);
            if (booking == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            return await _repositoryService.JobLogsRepository.GetAllReadonly()
                .Where(x => x.parent_table == "EBOOKING" && x.related_key == booking.pk)
                .OrderByDescending(x => x.event_time)
                .Select(x => new BookingStatusLogOutput
                {
                    bkg_consign_no = x.reference,
                    action = x.event_name,
                    operator_user = x.create_user,
                    action_time = x.event_time,
                })
                .ToListAsync();
        }

        public async Task<BookingSubmitOutput> Submit(BookingSubmitInput input)
        {
            if (input == null || input.Id <= 0 || string.IsNullOrWhiteSpace(input.pk))
            {
                throw new AppException("Booking id and pk are required.");
            }

            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            var ebooking = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                .FirstOrDefaultAsync(x =>
                    x.Id == input.Id &&
                    x.pk == input.pk &&
                    x.bkg_org_header_pk == orgHeaderPk &&
                    x.bkg_is_cancelled == 0);

            if (ebooking == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            var currentStatus = ebooking.bkg_status?.Trim();
            if (string.Equals(currentStatus, "Accept", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "Release", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "SI_Submit", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "Cancel", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "Request for Approve", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "Approved", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "Booking Released", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "SI Submitted", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "Booking Completed", StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException($"The current eBooking status is {currentStatus} and cannot be submitted.");
            }

            var comboboxConfig = await _appComboboxService.ComboboxConfig();
            var deptPk = comboboxConfig.originTypes
                .FirstOrDefault(x => string.Equals(x.rl_code, ebooking.bkg_origin?.Trim(), StringComparison.OrdinalIgnoreCase))
                ?.dept_pk;
            const string organizationSql = @"
SELECT TOP 1
    c.pk AS company_pk,
    b.pk AS branch_pk,
    d.pk AS dept_pk
FROM dbo.sys_branch b
INNER JOIN dbo.sys_dept d
    ON d.sys_branch = b.pk
INNER JOIN dbo.sys_company c
    ON c.pk = d.sys_company
WHERE d.pk = @dept_pk
  AND b.is_active = 1
  AND c.is_active = 1
  AND d.is_active = 1;
";
            var organization = await _appSqlServerRepository.QueryFirstOrDefaultAsync<dynamic>(organizationSql, new { dept_pk = deptPk });
            string companyPk = organization?.company_pk;
            string branchPk = organization?.branch_pk;

            var addresses = await _repositoryService.AddJobAddressRepository.GetAllReadonly()
                .Where(x => x.add_parent_id == ebooking.pk
                    && x.add_parent_table_code == "EBOOKING_BKG"
                    && x.add_is_active == 1)
                .ToListAsync();
            var packings = await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                .Where(x => x.pac_bkg == ebooking.pk)
                .OrderBy(x => x.Id)
                .ToListAsync();
            var isContainerMode = ebooking.bkg_transport_mode == "SEA" && ebooking.bkg_packing_mode == "FCL";
            object BuildParty(string addressType)
            {
                var address = addresses.FirstOrDefault(x => x.add_address_type == addressType);
                return new
                {
                    code = address?.add_address_code,
                    name = address?.add_address_name,
                    address1 = address?.add_address1,
                    address2 = address?.add_address2,
                    address3 = address?.add_address3,
                    city = address?.add_city,
                    postal_code = address?.add_postal_code,
                    country = address?.add_country_code,
                    phone = address?.add_phone,
                    fax = address?.add_fax,
                    email = address?.add_email,
                };
            }

            await _freightBookingImportClient.ImportAsync(new
            {
                ebookings = new[]
                {
                    new
                    {
                        ebooking_number = ebooking.bkg_consign_no,
                        booking_reference = ebooking.bkg_booking_reference,
                        house_bill_of_lading = ebooking.bkg_house_bill,
                        container_mode = ebooking.bkg_packing_mode,
                        containers = isContainerMode
                            ? packings.Select(x => (object)new
                            {
                                equipment_type = x.pac_container_type,
                                quantity = x.pac_container_count?.ToString(CultureInfo.InvariantCulture),
                                container_number = x.pac_container_num,
                            }).ToArray()
                            : Array.Empty<object>(),
                        cargo_items = !isContainerMode
                            ? packings.Select(x => (object)new
                            {
                                container_no = x.pac_container_num,
                                marks = x.pac_marks_and_numbers,
                                description = x.pac_description,
                                hs_code = x.pac_harmonised_code,
                                packages = x.pac_package_count,
                                gross_weight = x.pac_gross_weight,
                                cbm = x.pac_actual_volume,
                                package_type = x.pac_pack_type,
                            }).ToArray()
                            : Array.Empty<object>(),
                        packages = ebooking.bkg_total_package_count,
                        package_type = ebooking.bkg_pack_type,
                        delivery_mode = ebooking.bkg_delivery_mode,
                        transport_mode = ebooking.bkg_transport_mode,
                        release_type = ebooking.bkg_release_type,
                        good_desc = ebooking.bkg_goods_description,
                        mark_no = ebooking.bkg_marks_nos,
                        origin = ebooking.bkg_origin,
                        destination = ebooking.bkg_destination,
                        carrier = ebooking.bkg_preferred_carrier,
                        etd = ebooking.bkg_etd,
                        eta = ebooking.bkg_eta,
                        freight_terms = ebooking.bkg_freight_terms,
                        incoterm = ebooking.bkg_inco,
                        gross_weight = ebooking.bkg_actual_weight,
                        gross_weight_uom = ebooking.bkg_unit_of_weight,
                        cbm = ebooking.bkg_actual_volume,
                        chargeable_weight = ebooking.bkg_actual_chargeable,
                        shipper = BuildParty("SHIPPER"),
                        consignee = BuildParty("CONSIGNEE"),
                        notify_party = BuildParty("NOTIFY_PARTY"),
                        notify_party2 = BuildParty("NOTIFY_PARTY2"),
                        bkg_allow_bcn = ebooking.bkg_allow_bcn,
                        org_header_pk = ebooking.bkg_org_header_pk,
                        dept_pk = deptPk,
                        branch_pk = branchPk,
                        company_pk = companyPk,
                        status = "Submit"
                    }
                }
            });

            var sjcBooking = await _repositoryService.BkgBookingRepository.GetAllReadonly()
                .Where(x => x.bkg_is_cancelled == 0
                    && x.bkg_is_ebooking == 1
                    && x.bkg_ebooking_number == ebooking.bkg_consign_no)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
            if (sjcBooking != null)
            {
                var existingPaths = await _repositoryService.JobEDocsRepository.GetAllReadonly()
                    .Where(x => x.parent_table == "BKG" && x.related_key == sjcBooking.pk)
                    .Select(x => x.file_path)
                    .ToListAsync();
                var ebookingDocuments = await _repositoryService.JobEDocsRepository.GetAllReadonly()
                    .Where(x => x.parent_table == "EBOOKING"
                        && x.related_key == ebooking.pk
                        && !existingPaths.Contains(x.file_path))
                    .ToListAsync();

                foreach (var source in ebookingDocuments)
                {
                    await _repositoryService.JobEDocsRepository.InsertAsync(new JOB_E_DOCS
                    {
                        pk = Guid.NewGuid().ToString(),
                        parent_table = "BKG",
                        related_key = sjcBooking.pk,
                        file_name = source.file_name,
                        file_type = source.file_type,
                        file_type_code = source.file_type_code,
                        file_type_name = source.file_type_name,
                        file_path = source.file_path,
                        ref_no = sjcBooking.bkg_consign_no,
                        remarks = source.remarks,
                        received_time = source.received_time,
                        company_pk = companyPk,
                        branch_pk = branchPk,
                        department_pk = deptPk,
                        create_user = source.create_user,
                        is_ebooking_visible = 1,
                        is_forward = 1,
                    });
                }
            }

            ebooking.bkg_status = "Submit";
            await _repositoryService.EbookingBkgBookingRepository.UpdateAsync(ebooking);
            await RecordStatusActionAndQueueEmail(ebooking, "Submit");

            return new BookingSubmitOutput
            {
                Id = ebooking.Id,
                pk = ebooking.pk,
                bkg_consign_no = ebooking.bkg_consign_no,
                bkg_status = "Submit",
            };
        }

        public async Task<BookingSiSubmitOutput> SiSubmit(BookingSubmitInput input)
        {
            if (input == null || input.Id <= 0 || string.IsNullOrWhiteSpace(input.pk))
            {
                throw new AppException("Booking id and pk are required.");
            }

            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            var ebooking = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                .FirstOrDefaultAsync(x =>
                    x.Id == input.Id &&
                    x.pk == input.pk &&
                    x.bkg_org_header_pk == orgHeaderPk &&
                    x.bkg_is_cancelled == 0);

            if (ebooking == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            if (!string.Equals(ebooking.bkg_status?.Trim(), "Release", StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException($"The current eBooking status is {ebooking.bkg_status} and cannot submit SI.");
            }

            var docData = await _repositoryService.EbookingJobDocDataRepository.GetAll()
                .FirstOrDefaultAsync(x => x.parent_table == "EBOOKING" && x.related_key == ebooking.pk);
            if (docData == null)
            {
                throw new AppException("Released Doc Data is required before submitting SI.");
            }
            if (input.doc_data != null)
            {
                // SI Submit 可更新提单方及船名航次，其余释放阶段资料保留 SJC 下发的值。
                docData.vessel_name = input.doc_data.vessel_name;
                docData.voyage_number = input.doc_data.voyage_number;
                docData.shipper_code = input.doc_data.shipper_code;
                docData.shipper_name = input.doc_data.shipper_name;
                docData.shipper_name_desc = input.doc_data.shipper_name_desc;
                docData.shipper_address1 = input.doc_data.shipper_address1;
                docData.shipper_address2 = input.doc_data.shipper_address2;
                docData.shipper_address3 = input.doc_data.shipper_address3;
                docData.shipper_address_desc = input.doc_data.shipper_address_desc;
                docData.shipper_city = input.doc_data.shipper_city;
                docData.shipper_state = input.doc_data.shipper_state;
                docData.shipper_postal = input.doc_data.shipper_postal;
                docData.shipper_country = input.doc_data.shipper_country;
                docData.shipper_contact = input.doc_data.shipper_contact;
                docData.shipper_email = input.doc_data.shipper_email;
                docData.shipper_phone = input.doc_data.shipper_phone;
                docData.shipper_fax = input.doc_data.shipper_fax;
                docData.shipper_contact_desc = input.doc_data.shipper_contact_desc;
                docData.consignee_code = input.doc_data.consignee_code;
                docData.consignee_name = input.doc_data.consignee_name;
                docData.consignee_name_desc = input.doc_data.consignee_name_desc;
                docData.consignee_address_desc = input.doc_data.consignee_address_desc;
                docData.consignee_address1 = input.doc_data.consignee_address1;
                docData.consignee_address2 = input.doc_data.consignee_address2;
                docData.consignee_address3 = input.doc_data.consignee_address3;
                docData.consignee_city = input.doc_data.consignee_city;
                docData.consignee_state = input.doc_data.consignee_state;
                docData.consignee_postal = input.doc_data.consignee_postal;
                docData.consignee_country = input.doc_data.consignee_country;
                docData.consignee_contact = input.doc_data.consignee_contact;
                docData.consignee_email = input.doc_data.consignee_email;
                docData.consignee_phone = input.doc_data.consignee_phone;
                docData.consignee_fax = input.doc_data.consignee_fax;
                docData.consignee_contact_desc = input.doc_data.consignee_contact_desc;
                docData.np1_address_desc = input.doc_data.np1_address_desc;
                docData.np1_code = input.doc_data.np1_code;
                docData.np1_name = input.doc_data.np1_name;
                docData.np1_address1 = input.doc_data.np1_address1;
                docData.np1_address2 = input.doc_data.np1_address2;
                docData.np1_address3 = input.doc_data.np1_address3;
                docData.np1_city = input.doc_data.np1_city;
                docData.np1_state = input.doc_data.np1_state;
                docData.np1_postal = input.doc_data.np1_postal;
                docData.np1_country = input.doc_data.np1_country;
                docData.np1_contact = input.doc_data.np1_contact;
                docData.np1_email = input.doc_data.np1_email;
                docData.np1_phone = input.doc_data.np1_phone;
                docData.np1_fax = input.doc_data.np1_fax;
                docData.np2_address_desc = input.doc_data.np2_address_desc;
                docData.np2_code = input.doc_data.np2_code;
                docData.np2_name = input.doc_data.np2_name;
                docData.np2_address1 = input.doc_data.np2_address1;
                docData.np2_address2 = input.doc_data.np2_address2;
                docData.np2_address3 = input.doc_data.np2_address3;
                docData.np2_city = input.doc_data.np2_city;
                docData.np2_state = input.doc_data.np2_state;
                docData.np2_postal = input.doc_data.np2_postal;
                docData.np2_country = input.doc_data.np2_country;
                docData.np2_contact = input.doc_data.np2_contact;
                docData.np2_email = input.doc_data.np2_email;
                docData.np2_phone = input.doc_data.np2_phone;
                docData.np2_fax = input.doc_data.np2_fax;
            }

            var comboboxConfig = await _appComboboxService.ComboboxConfig();
            var deptPk = comboboxConfig.originTypes
                .FirstOrDefault(x => string.Equals(x.rl_code, ebooking.bkg_origin?.Trim(), StringComparison.OrdinalIgnoreCase))
                ?.dept_pk;
            const string organizationSql = @"
SELECT TOP 1
    c.pk AS company_pk,
    b.pk AS branch_pk,
    d.pk AS dept_pk
FROM dbo.sys_branch b
INNER JOIN dbo.sys_dept d
    ON d.sys_branch = b.pk
INNER JOIN dbo.sys_company c
    ON c.pk = d.sys_company
WHERE d.pk = @dept_pk
  AND b.is_active = 1
  AND c.is_active = 1
  AND d.is_active = 1;
";
            var organization = await _appSqlServerRepository.QueryFirstOrDefaultAsync<dynamic>(organizationSql, new { dept_pk = deptPk });
            string companyPk = organization?.company_pk;
            string branchPk = organization?.branch_pk;

            await _freightBookingImportClient.ImportAsync(new
            {
                ebookings = new[]
                {
                    new
                    {
                        ebooking_number = ebooking.bkg_consign_no,
                        booking_reference = ebooking.bkg_booking_reference,
                        house_bill_of_lading = ebooking.bkg_house_bill,
                        container_mode = ebooking.bkg_packing_mode,
                        packages = ebooking.bkg_total_package_count,
                        package_type = ebooking.bkg_pack_type,
                        delivery_mode = ebooking.bkg_delivery_mode,
                        transport_mode = ebooking.bkg_transport_mode,
                        release_type = ebooking.bkg_release_type,
                        good_desc = ebooking.bkg_goods_description,
                        mark_no = ebooking.bkg_marks_nos,
                        origin = ebooking.bkg_origin,
                        destination = ebooking.bkg_destination,
                        carrier = ebooking.bkg_preferred_carrier,
                        etd = ebooking.bkg_etd,
                        eta = ebooking.bkg_eta,
                        freight_terms = ebooking.bkg_freight_terms,
                        incoterm = ebooking.bkg_inco,
                        gross_weight = ebooking.bkg_actual_weight,
                        gross_weight_uom = ebooking.bkg_unit_of_weight,
                        cbm = ebooking.bkg_actual_volume,
                        chargeable_weight = ebooking.bkg_actual_chargeable,
                        bkg_allow_bcn = ebooking.bkg_allow_bcn,
                        org_header_pk = ebooking.bkg_org_header_pk,
                        dept_pk = deptPk,
                        branch_pk = branchPk,
                        company_pk = companyPk,
                        status = "SI_Submit",
                        doc_data = ObjectMapper.Map<JobDocDataDtoOutput>(docData)
                    }
                }
            }, "Booking Completed");

            ebooking.bkg_status = "Booking Completed";
            await _repositoryService.EbookingBkgBookingRepository.UpdateAsync(ebooking);
            await RecordStatusActionAndQueueEmail(ebooking, "SI Submit");

            return new BookingSiSubmitOutput
            {
                Id = ebooking.Id,
                pk = ebooking.pk,
                bkg_consign_no = ebooking.bkg_consign_no,
                bkg_status = ebooking.bkg_status,
            };
        }

        public async Task<BookingSubmitOutput> Cancel(BookingCancelInput input)
        {
            if (input == null || input.Id <= 0 || string.IsNullOrWhiteSpace(input.pk))
            {
                throw new AppException("Booking id and pk are required.");
            }

            if (string.IsNullOrWhiteSpace(input.cancel_reason))
            {
                throw new AppException("Cancellation reason is required.");
            }

            var orgHeaderPk = await GetRequiredOrgHeaderPk();
            var ebooking = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == input.Id
                    && x.pk == input.pk
                    && x.bkg_org_header_pk == orgHeaderPk
                    && x.bkg_is_cancelled == 0);

            if (ebooking == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            var currentStatus = ebooking.bkg_status?.Trim();
            if (string.Equals(currentStatus, "Accept", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "Release", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "SI_Submit", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "SI Submitted", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "Booking Completed", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentStatus, "Cancel", StringComparison.OrdinalIgnoreCase))
            {
                throw new AppException("The current eBooking status is invalid for cancellation.");
            }

            await _appSqlServerRepository.ExecuteAsync(@"
UPDATE ebooking_bkg_booking
SET bkg_status = @status,
    bkg_cancel_reason = @cancel_reason,
    LastModificationTime = GETUTCDATE()
WHERE Id = @id
  AND pk = @pk
  AND bkg_org_header_pk = @org_header_pk
  AND bkg_is_cancelled = 0;", new
            {
                status = "Cancel",
                cancel_reason = input.cancel_reason.Trim(),
                id = ebooking.Id,
                pk = ebooking.pk,
                org_header_pk = orgHeaderPk,
            });

            ebooking.bkg_status = "Cancel";

            return new BookingSubmitOutput
            {
                Id = ebooking.Id,
                pk = ebooking.pk,
                bkg_consign_no = ebooking.bkg_consign_no,
                bkg_status = ebooking.bkg_status,
            };
        }

        private AddJobAddressCreateUpdateDtoInput MapAddress(
            List<ADD_JOB_ADDRESS> addresses,
            string addressType)
        {
            var address = addresses.FirstOrDefault(x => x.add_address_type == addressType);
            if (address == null)
            {
                return new AddJobAddressCreateUpdateDtoInput();
            }

            var output = ObjectMapper.Map<AddJobAddressCreateUpdateDtoInput>(address);
            output.Id = 0;
            output.pk = null;
            return output;
        }

        private async Task RecordStatusActionAndQueueEmail(EBOOKING_BKG_BOOKING ebooking, string action)
        {
            var eventTime = DateTime.UtcNow;
            var operatorUser = AbpSession.UserId?.ToString();
            await _repositoryService.JobLogsRepository.InsertAsync(new JOB_LOGS
            {
                pk = Guid.NewGuid().ToString(),
                parent_table = "EBOOKING",
                related_key = ebooking.pk,
                event_code = action == "Submit" ? "EBOOKING_SUBMIT" : "EBOOKING_SI_SUBMIT",
                event_name = action,
                event_time = eventTime,
                posted_time = eventTime,
                reference = ebooking.bkg_consign_no,
                event_details = $"eBooking {ebooking.bkg_consign_no} {action} succeeded.",
                create_user = operatorUser,
            });

            var sjcBooking = await _repositoryService.BkgBookingRepository.GetAllReadonly()
                .Where(x => x.bkg_is_ebooking == 1 && x.bkg_ebooking_number == ebooking.bkg_consign_no)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
            var jobNo = sjcBooking == null
                ? null
                : await _repositoryService.JobJobRepository.GetAllReadonly()
                    .Where(x => x.job_parent_table_code == "BKG" && x.job_parent_id == sjcBooking.pk)
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.job_job_num)
                    .FirstOrDefaultAsync();
            var addresses = await _repositoryService.AddJobAddressRepository.GetAllReadonly()
                .Where(x => x.add_parent_id == ebooking.pk && x.add_parent_table_code == "EBOOKING_BKG" && x.add_is_active == 1)
                .ToListAsync();

            await _backgroundJobManager.EnqueueAsync<SendEbookingStatusEmailJob, SendEbookingStatusEmailJobArgs>(
                new SendEbookingStatusEmailJobArgs
                {
                    action = action,
                    ebooking_no = ebooking.bkg_consign_no,
                    booking_no = sjcBooking?.bkg_consign_no,
                    job_no = jobNo,
                    // Submit / SI Submit 此时可能尚未产生 Shipment；不可把 Booking No. 误填为 Shipment No.
                    shipment_no = null,
                    shipper = addresses.FirstOrDefault(x => x.add_address_type == "SHIPPER")?.add_address_name,
                    consignee = addresses.FirstOrDefault(x => x.add_address_type == "CONSIGNEE")?.add_address_name,
                    origin = ebooking.bkg_origin,
                    destination = ebooking.bkg_destination,
                    etd = ebooking.bkg_etd,
                    eta = ebooking.bkg_eta,
                });
        }

        private async Task<string> GetRequiredOrgHeaderPkForQueryPage()
        {
            var session = await _sessionManager.UserSession();
            return session?.org_header_pk;
        }

        private async Task<string> GetRequiredOrgHeaderPk()
        {
            var orgHeaderPk = await GetRequiredOrgHeaderPkForQueryPage();
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                throw new AppException("User organization not found.");
            }

            return orgHeaderPk;
        }
    }
}
