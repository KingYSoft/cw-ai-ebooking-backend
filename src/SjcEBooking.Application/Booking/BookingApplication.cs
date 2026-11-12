using Abp.Application.Services.Dto;
using Abp.Json;
using Facade.AutoMapper;
using Facade;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Booking.Dto;
using SjcEBooking.Application.Booking.helpers;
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
using Abp.Configuration;
using Abp.Domain.Uow;
using SjcEBooking.Application.Booking.Job;
using SjcEBooking.Application.ThirdPartyClient;
using SjcEBooking.DomainService.Share;
using System.Transactions;
using SjcEBooking.DomainService.Authorization.Session.Dto;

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
            "bkg_status",
            "bkg_origin",
            "bkg_destination",
            "bkg_etd",
            "bkg_eta",
            "bkg_cargo_ready",
            "bkg_po_number",
            "bkg_so_number",
        };

        private static readonly IReadOnlyDictionary<string, string> ActiveStatusToBookingStatus =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Saved"] = "Draft",
                ["Submitted"] = "Submit",
                ["Processing"] = "Accept",
                ["Pending Approve"] = "Pending Approve",
                ["Request for Approve"] = "Submit",
                ["Approved"] = "Accept",
                ["Booking Released"] = "Release",
                ["SI Submitted"] = "SI_Submit",
                ["Booking Completed"] = "Booking Completed",
                ["Cancel"] = "Cancel",
            };

        private readonly IRepositoryService _repositoryService;
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        private readonly ISessionManager _sessionManager;
        private readonly ISequenceService _sequenceService;
        private readonly FreightBookingImportClient _freightBookingImportClient;
        private readonly IAppComboboxService _appComboboxService;
        private readonly IBackgroundJobManager _backgroundJobManager;
        private readonly ISettingManager _settingManager;
        private readonly ThirdPartyOCRApiClient _thirdPartyOCRApiClient;
        private readonly IFacadeConfiguration _facadeConfiguration;

        public BookingApplication(
            IRepositoryService repositoryService,
            ISessionManager sessionManager,
            ISequenceService sequenceService,
            IAppSqlServerRepository appSqlServerRepository,
            FreightBookingImportClient freightBookingImportClient,
            IAppComboboxService appComboboxService,
            IBackgroundJobManager backgroundJobManager,
            ISettingManager settingManager,
            ThirdPartyOCRApiClient thirdPartyOCRApiClient,
            IFacadeConfiguration facadeConfiguration)
        {
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
            _sequenceService = sequenceService;
            _appSqlServerRepository = appSqlServerRepository;
            _freightBookingImportClient = freightBookingImportClient;
            _appComboboxService = appComboboxService;
            _backgroundJobManager = backgroundJobManager;
            _settingManager = settingManager;
            _thirdPartyOCRApiClient = thirdPartyOCRApiClient;
            _facadeConfiguration = facadeConfiguration;
        }

        public static IQueryable<EBOOKING_BKG_BOOKING> ApplyBookings(
            IQueryable<EBOOKING_BKG_BOOKING> query,
            BookingQueryPageInput input,
            UserSessionInfoDto userSession,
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

            foreach (var filter in filters.Where(x =>
                         string.Equals(x.key, "active_status", StringComparison.OrdinalIgnoreCase)))
            {
                filter.key = "bkg_status";
                filter.val = string.Join(",", filter.val
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(value => value.Trim())
                    .Where(value => value.Length > 0)
                    .Select(value => ActiveStatusToBookingStatus.TryGetValue(value, out var bookingStatus)
                        ? bookingStatus
                        : value));
            }

            return query
                .Where(x => (x.bkg_org_header_pk == orgHeaderPk
                    || userSession.agent_org_header_pk_list.Contains(x.bkg_agent_org_header_pk)
                    || userSession.shipper_org_header_pk_list.Contains(x.bkg_shipper_org_header_pk)
                    || userSession.consignee_org_header_pk_list.Contains(x.bkg_consignee_org_header_pk)
                )
                 && x.bkg_is_cancelled == 0)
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
            var userSession = await _sessionManager.UserSession();
            var query = _repositoryService.EbookingBkgBookingRepository.GetAllReadonly();
            query = ApplyBookings(query, input, userSession, orgHeaderPk);

            var totalCount = await query.CountAsync();
            query = !string.IsNullOrWhiteSpace(input.Sorting) &&
                    input.Sorting.Contains("ASC", StringComparison.OrdinalIgnoreCase)
                ? query.OrderBy(x => x.Id)
                : query.OrderByDescending(x => x.Id);

            var items = await query.Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();
            var dtos = ObjectMapper.Map<List<EbookingBkgBookingDtoOutput>>(items);
            foreach (var dto in dtos)
            {
                dto.active_status = GetActiveStatus(dto.bkg_status);
            }

            var linkedBookingNumbers = items
                .Where(x => !string.IsNullOrWhiteSpace(x.bkg_consign_no))
                .Select(x => x.bkg_consign_no.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var linkedStatuses = linkedBookingNumbers.Count > 0
                ? await _repositoryService.BkgBookingRepository.GetAllReadonly()
                    .Where(x => x.bkg_is_ebooking == 1
                        && x.bkg_is_cancelled == 0
                        && linkedBookingNumbers.Contains(x.bkg_ebooking_number))
                    .Select(x => new { x.bkg_ebooking_number, x.bkg_status })
                    .ToListAsync()
                : null;
            if (linkedBookingNumbers.Count > 0)
            {
                foreach (var dto in dtos)
                {
                    var linked = linkedStatuses.FirstOrDefault(x =>
                        string.Equals(x.bkg_ebooking_number, dto.bkg_consign_no, StringComparison.OrdinalIgnoreCase));
                    if (IsBookingStatus(dto.bkg_status, "Pending Approve"))
                    {
                        dto.active_status = GetActiveStatus(linked?.bkg_status ?? "Submit");
                    }
                    ApplyActionPermissions(dto, linked?.bkg_status);
                }
            }
            else
            {
                foreach (var dto in dtos)
                {
                    ApplyActionPermissions(dto, null);
                }
            }

            var bookingPks = items
                .Select(x => x.pk)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
            if (bookingPks.Count > 0)
            {
                // 列表只需要 Shipper / Consignee 名称；批量读取地址，避免逐条调用详情接口造成 N+1 查询。
                var addressNames = await _repositoryService.AddJobAddressRepository.GetAllReadonly()
                    .Where(x => bookingPks.Contains(x.add_parent_id)
                        && x.add_parent_table_code == "EBOOKING_BKG"
                        && x.add_is_active == 1
                        && (x.add_address_type == "SHIPPER" || x.add_address_type == "CONSIGNEE"))
                    .Select(x => new
                    {
                        x.add_parent_id,
                        x.add_address_type,
                        x.add_address_name,
                    })
                    .ToListAsync();

                var packingRows = await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                    .Where(x => bookingPks.Contains(x.pac_bkg) && x.pac_is_active == 1)
                    .Select(x => new
                    {
                        x.pac_bkg,
                        x.pac_container_count,
                        x.pac_container_type,
                    })
                    .ToListAsync();

                var docDataRows = await _repositoryService.EbookingJobDocDataRepository.GetAllReadonly()
                    .Where(x => x.parent_table == "EBOOKING" && bookingPks.Contains(x.related_key))
                    .Select(x => new
                    {
                        x.related_key,
                        x.vessel_name,
                        x.voyage_number,
                    })
                    .ToListAsync();

                var shipperNames = addressNames
                    .Where(x => x.add_address_type == "SHIPPER")
                    .GroupBy(x => x.add_parent_id)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Select(a => a.add_address_name)
                            .FirstOrDefault(a => !string.IsNullOrWhiteSpace(a))?.Trim());
                var consigneeNames = addressNames
                    .Where(x => x.add_address_type == "CONSIGNEE")
                    .GroupBy(x => x.add_parent_id)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Select(a => a.add_address_name)
                            .FirstOrDefault(a => !string.IsNullOrWhiteSpace(a))?.Trim());

                var packingSummary = packingRows
                    .Where(x => !string.IsNullOrWhiteSpace(x.pac_bkg))
                    .GroupBy(x => x.pac_bkg)
                    .ToDictionary(
                        x => x.Key,
                        x => new
                        {
                            container_count = x.Any(row => row.pac_container_count.HasValue)
                                ? x.Sum(row => row.pac_container_count ?? 0)
                                : (int?)null,
                            container_type = string.Join(", ", x
                                .Select(row => row.pac_container_type?.Trim())
                                .Where(type => !string.IsNullOrWhiteSpace(type))
                                .Distinct(StringComparer.OrdinalIgnoreCase)),
                        });

                var docDataByBooking = docDataRows
                    .Where(x => !string.IsNullOrWhiteSpace(x.related_key))
                    .GroupBy(x => x.related_key)
                    .ToDictionary(x => x.Key, x => x.First());

                foreach (var dto in dtos)
                {
                    if (string.IsNullOrWhiteSpace(dto.pk))
                    {
                        continue;
                    }

                    if (shipperNames.TryGetValue(dto.pk, out var shipperName))
                    {
                        dto.shipper_name = shipperName;
                    }

                    if (consigneeNames.TryGetValue(dto.pk, out var consigneeName))
                    {
                        dto.consignee_name = consigneeName;
                    }

                    if (packingSummary.TryGetValue(dto.pk, out var summary))
                    {
                        dto.container_count = summary.container_count;
                        dto.container_type = string.IsNullOrWhiteSpace(summary.container_type)
                            ? null
                            : summary.container_type;
                    }

                    if (docDataByBooking.TryGetValue(dto.pk, out var docData))
                    {
                        dto.vessel_name = docData.vessel_name?.Trim();
                        dto.voyage_number = docData.voyage_number?.Trim();
                    }
                }
            }

            return new BookingQueryPageOutput(totalCount, dtos);
        }

        public async Task<BookingDetailOutput> Detail(string pk)
        {
            if (string.IsNullOrWhiteSpace(pk))
            {
                throw new AppException(L("RecordNotFound"));
            }

            var entity = await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x =>
                    x.pk == pk &&
                    x.bkg_is_cancelled == 0);

            if (entity == null)
            {
                throw new AppException(L("RecordNotFound"));
            }
            var output = ObjectMapper.Map<BookingDetailOutput>(entity);
            output.active_status = GetActiveStatus(output.bkg_status);
            string linkedSjcStatus = null;
            if (IsBookingStatus(entity.bkg_status, "Pending Approve"))
            {
                var linked = await _repositoryService.BkgBookingRepository.GetAllReadonly()
                    .Where(x => x.bkg_is_ebooking == 1
                        && x.bkg_is_cancelled == 0
                        && x.bkg_ebooking_number == entity.bkg_consign_no)
                    .Select(x => new { x.bkg_status })
                    .FirstOrDefaultAsync();
                linkedSjcStatus = linked?.bkg_status;
                output.active_status = GetActiveStatus(linkedSjcStatus ?? "Submit");
            }
            else
            {
                linkedSjcStatus = await _repositoryService.BkgBookingRepository.GetAllReadonly()
                    .Where(x => x.bkg_is_ebooking == 1
                        && x.bkg_is_cancelled == 0
                        && x.bkg_ebooking_number == entity.bkg_consign_no)
                    .Select(x => x.bkg_status)
                    .FirstOrDefaultAsync();
            }
            ApplyActionPermissions(output, linkedSjcStatus);
            var docData = await _repositoryService.EbookingJobDocDataRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.parent_table == "EBOOKING" && x.related_key == entity.pk);
            output.doc_data = docData == null
                ? new JobDocDataDtoOutput()
                : ObjectMapper.Map<JobDocDataDtoOutput>(docData);
            output.doc_data.no_of_package_desc = string.IsNullOrWhiteSpace(output.doc_data.no_of_package_desc)
                ? FormatDocValue(entity.bkg_total_package_count, entity.bkg_pack_type)
                : output.doc_data.no_of_package_desc;
            output.doc_data.gross_weight_desc = string.IsNullOrWhiteSpace(output.doc_data.gross_weight_desc)
                ? FormatDocValue(entity.bkg_actual_weight, entity.bkg_unit_of_weight)
                : output.doc_data.gross_weight_desc;
            output.doc_data.cbm_desc = string.IsNullOrWhiteSpace(output.doc_data.cbm_desc)
                ? FormatDocValue(entity.bkg_actual_volume, entity.bkg_unit_of_volume)
                : output.doc_data.cbm_desc;
            var items = await _repositoryService.PacJobPackingRepository.GetAllReadonly()
               .Where(x => x.pac_bkg == entity.pk)
               .OrderBy(x => x.Id)
               .ToListAsync();
            output.pac_list = ObjectMapper.Map<List<PacJobPackingDtoOutput>>(items);
            var siItems = await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                .Where(x => x.pac_e_bkg == entity.pk && x.pac_is_active == 1)
                .OrderBy(x => x.Id)
                .ToListAsync();
            output.si_pac_list = ObjectMapper.Map<List<PacJobPackingDtoOutput>>(siItems);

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

        private static string FormatDocValue(decimal? value, string unit)
        {
            return value.HasValue ? $"{value.Value.ToString(CultureInfo.InvariantCulture)} {unit}".Trim() : null;
        }

        private static string FormatDocValue(int? value, string unit)
        {
            return value.HasValue ? $"{value.Value} {unit}".Trim() : null;
        }

        private static string GetActiveStatus(string status)
        {
            return NormalizeBookingStatus(status) switch
            {
                "Draft" => "Saved",
                "Submit" => "Submitted",
                "Accept" => "Processing",
                "Pending Approve" => "Pending Approve",
                "Release" => "Booking Released",
                "SI_Submit" => "SI Submitted",
                "Booking Completed" => "Booking Completed",
                "Cancel" => "Cancel",
                _ => "Saved",
            };
        }

        private static string NormalizeBookingStatus(string status)
        {
            var normalizedStatus = status?.Trim();
            return string.Equals(normalizedStatus, "Request for Approve", StringComparison.OrdinalIgnoreCase)
                ? "Submit"
                : normalizedStatus;
        }

        public Task<BookingSaveOutput> Save(BookingSaveInput input)
        {
            return SaveInternal(input, allowSubmitUpdate: false);
        }

        private async Task<BookingSaveOutput> SaveInternal(BookingSaveInput input, bool allowSubmitUpdate)
        {
            input ??= new BookingSaveInput();
            input.pac_list ??= new List<PacJobPackingCreateUpdateDtoInput>();
            input.shipper ??= new AddJobAddressCreateUpdateDtoInput();
            input.consignee ??= new AddJobAddressCreateUpdateDtoInput();
            input.notify_party ??= new AddJobAddressCreateUpdateDtoInput();
            input.notify_party2 ??= new AddJobAddressCreateUpdateDtoInput();
            input.pickup ??= new AddJobAddressCreateUpdateDtoInput();

            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session.org_header_pk;
            using var uow = BeginBookingTransaction();

            EBOOKING_BKG_BOOKING entity = null;
            if (input.Id > 0)
            {
                entity = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                    .FirstOrDefaultAsync(x => x.Id == input.Id && x.bkg_is_cancelled == 0);
                if (entity == null)
                {
                    throw new AppException(L("RecordNotFound"));
                }
                if (IsBookingStatus(entity.bkg_status, "Release"))
                {
                    ApplySiEditableBookingFields(entity, input);
                    await SaveSiDocData(entity, input.doc_data);
                    await SaveEbookingSiPackings(entity.pk, input.si_pac_list);
                    await SaveEbookingSiAddresses(entity.pk, input);
                    await uow.CompleteAsync();
                    Logger.Info($"eBooking SI Save completed. BookingNo={entity.bkg_consign_no}, PackingRows={input.si_pac_list?.Count ?? 0}");
                    return new BookingSaveOutput
                    {
                        Id = entity.Id,
                        pk = entity.pk,
                        bkg_consign_no = entity.bkg_consign_no,
                        can_save = true,
                        can_submit = false,
                    };
                }
                if (IsBookingStatus(entity.bkg_status, "Pending Approve"))
                {
                    throw new AppException("The booking is pending modification approval.");
                }
                if (IsBookingStatus(entity.bkg_status, "Booking Completed")
                    || IsBookingStatus(entity.bkg_status, "Completed"))
                {
                    throw new AppException($"The current eBooking status is {entity.bkg_status} and cannot be saved.");
                }
                // Submit 后仅允许再次 Submit；外部 Save 只允许 Draft 阶段。
                if (!IsBookingStatus(entity.bkg_status, "Draft")
                    && !(allowSubmitUpdate && IsBookingStatus(entity.bkg_status, "Submit")))
                {
                    throw new AppException("The booking cannot be edited. Request for Modification before changing booking details.");
                }
                await EnsureBookingNotConverted(entity);
            }

            if (string.IsNullOrWhiteSpace(input.bkg_cargo_ready))
            {
                throw new AppException("Cargo Ready Date is required.");
            }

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

            if (input.Id > 0)
            {
                // 更新字段，确保基础字段和隔离字段不被输入覆盖。
                entity = ObjectMapper.Map(input, entity, opt =>
                {
                    opt.ForMember(d => d.Id, opt => opt.Ignore())
                        .ForMember(d => d.pk, opt => opt.Ignore())
                        .ForMember(d => d.bkg_consign_no, opt => opt.Ignore())
                        .ForMember(d => d.bkg_org_header_pk, opt => opt.Ignore())
                        .ForMember(d => d.bkg_is_cancelled, opt => opt.Ignore())
                        .ForMember(d => d.bkg_is_forward_registered, opt => opt.Ignore())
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
                entity.bkg_is_forward_registered = 0;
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

            await SaveEbookingSiAddresses(entity.pk, input);

            await SaveSiDocData(entity, input.doc_data);
            await uow.CompleteAsync();
            Logger.Info($"eBooking Save completed. BookingNo={entity.bkg_consign_no}, Status={entity.bkg_status}, PackingRows={input.pac_list.Count}, SiPackingRows={input.si_pac_list?.Count ?? 0}, InternalSubmitUpdate={allowSubmitUpdate}");

            return new BookingSaveOutput
            {
                Id = entity.Id,
                pk = entity.pk,
                bkg_consign_no = entity.bkg_consign_no,
                can_save = true,
                can_submit = true,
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

            var source = await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == input.pk);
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
        /// 查询 eBooking 的状态操作日志。
        /// </summary>
        public async Task<List<BookingStatusLogOutput>> QueryStatusLogs(string pk)
        {
            if (string.IsNullOrWhiteSpace(pk))
            {
                throw new AppException("Booking pk is required.");
            }

            var booking = await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == pk);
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

            var ebooking = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                .FirstOrDefaultAsync(x =>
                    x.Id == input.Id &&
                    x.pk == input.pk &&
                    x.bkg_is_cancelled == 0);

            if (ebooking == null)
            {
                throw new AppException(L("RecordNotFound"));
            }

            var currentStatus = ebooking.bkg_status?.Trim();
            if (!IsBookingStatus(currentStatus, "Draft") && !IsBookingStatus(currentStatus, "Submit"))
            {
                throw new AppException($"The current eBooking status is {currentStatus} and cannot be submitted.");
            }
            if (string.IsNullOrWhiteSpace(ebooking.bkg_cargo_ready))
            {
                throw new AppException("Cargo Ready Date is required.");
            }
            await EnsureBookingNotConverted(ebooking);

            await SaveInternal(input, allowSubmitUpdate: true);
            ebooking = await _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x =>
                    x.Id == input.Id &&
                    x.pk == input.pk &&
                    x.bkg_is_cancelled == 0);

            var comboboxConfig = await _appComboboxService.ComboboxConfig();
            var deptPk = comboboxConfig.originTypes
                .FirstOrDefault(x => string.Equals(x.rl_code, ebooking.bkg_origin?.Trim(), StringComparison.OrdinalIgnoreCase))
                ?.dept_pk;
            if (string.IsNullOrWhiteSpace(deptPk))
            {
                throw new AppException($"No department mapping is configured for origin {ebooking.bkg_origin}.");
            }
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
            if (string.IsNullOrWhiteSpace(companyPk) || string.IsNullOrWhiteSpace(branchPk))
            {
                throw new AppException($"The department mapping for origin {ebooking.bkg_origin} is invalid.");
            }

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
            Logger.Info($"eBooking Submit started. BookingNo={ebooking.bkg_consign_no}, Status={currentStatus}, Origin={ebooking.bkg_origin}, DeptPk={deptPk}, BranchPk={branchPk}, CompanyPk={companyPk}, PackingRows={packings.Count}, ContainerIdentityDeferred=true");
            object BuildParty(string addressType)
            {
                var address = addresses.FirstOrDefault(x => x.add_address_type == addressType);
                return new
                {
                    code = address?.add_address_code,
                    name = address?.add_address_name,
                    contact = address?.add_contact,
                    address1 = address?.add_address1,
                    address2 = address?.add_address2,
                    address3 = address?.add_address3,
                    city = address?.add_city,
                    state = address?.add_state,
                    postal_code = address?.add_postal_code,
                    country = address?.add_country_code,
                    phone = address?.add_phone,
                    mobile = address?.add_mobile,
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
                                is_soc = x.pac_is_soc,
                                packages = x.pac_package_count,
                                gross_weight = x.pac_gross_weight,
                                gross_weight_uom = x.pac_weight_unit,
                                volume_weight = x.pac_volume_weight,
                                volume_weight_uom = x.pac_volume_weight_unit,
                                chargeable_weight = x.pac_chargeable_weight,
                                chargeable_weight_uom = x.pac_chargeable_weight_unit,
                                cbm = x.pac_actual_volume,
                                cbm_uom = x.pac_actual_volume_uom,
                                length = x.pac_length,
                                width = x.pac_width,
                                height = x.pac_height,
                                uom = x.pac_uom,
                                marks = x.pac_marks_and_numbers,
                                description = x.pac_description,
                                hs_code = x.pac_harmonised_code,
                                commodity = x.pac_commodity,
                                package_type = x.pac_pack_type,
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
                                gross_weight_uom = x.pac_weight_unit,
                                cbm = x.pac_actual_volume,
                                cbm_uom = x.pac_actual_volume_uom,
                                volume_weight = x.pac_volume_weight,
                                volume_weight_uom = x.pac_volume_weight_unit,
                                chargeable_weight = x.pac_chargeable_weight,
                                chargeable_weight_uom = x.pac_chargeable_weight_unit,
                                length = x.pac_length,
                                width = x.pac_width,
                                height = x.pac_height,
                                uom = x.pac_uom,
                                container_count = x.pac_container_count,
                                container_type = x.pac_container_type,
                                package_type = x.pac_pack_type,
                            }).ToArray()
                            : Array.Empty<object>(),
                        packages = ebooking.bkg_total_package_count,
                        package_type = ebooking.bkg_pack_type,
                        delivery_mode = ebooking.bkg_delivery_mode,
                        transport_mode = ebooking.bkg_transport_mode,
                        release_type = ebooking.bkg_release_type,
                        so_number = ebooking.bkg_so_number,
                        po_number = ebooking.bkg_po_number,
                        contract_number = ebooking.bkg_carrier_contract_number,
                        good_desc = ebooking.bkg_goods_description,
                        mark_no = ebooking.bkg_marks_nos,
                        service_level = ebooking.bkg_service_level,
                        additional_terms = ebooking.bkg_additional_terms,
                        goods_value = ebooking.bkg_goods_value,
                        goods_value_currency = ebooking.bkg_goods_value_currency,
                        insurance_value = ebooking.bkg_insurance_value,
                        insurance_currency = ebooking.bkg_insurance_currency,
                        origin = ebooking.bkg_origin,
                        destination = ebooking.bkg_destination,
                        port_of_load = new
                        {
                            name = ebooking.bkg_load_port_name,
                            unlocode = ebooking.bkg_load_port,
                        },
                        port_of_discharge = new
                        {
                            name = ebooking.bkg_discharge_port_name,
                            unlocode = ebooking.bkg_discharge_port,
                        },
                        carrier = ebooking.bkg_preferred_carrier,
                        etd = ebooking.bkg_etd,
                        eta = ebooking.bkg_eta,
                        freight_terms = ebooking.bkg_freight_terms,
                        incoterm = ebooking.bkg_inco,
                        gross_weight = ebooking.bkg_actual_weight,
                        gross_weight_uom = ebooking.bkg_unit_of_weight,
                        cbm = ebooking.bkg_actual_volume,
                        cbm_uom = ebooking.bkg_unit_of_volume,
                        chargeable_weight = ebooking.bkg_actual_chargeable,
                        chargeable_weight_uom = ebooking.bkg_actual_chargeable_unit,
                        volume_weight = ebooking.bkg_volume_weight,
                        volume_weight_uom = ebooking.bkg_volume_weight_unit,
                        commodity = ebooking.bkg_commodity,
                        cargo_ready_date = ebooking.bkg_cargo_ready,
                        shipper = BuildParty("SHIPPER"),
                        consignee = BuildParty("CONSIGNEE"),
                        notify_party = BuildParty("NOTIFY_PARTY"),
                        notify_party2 = BuildParty("NOTIFY_PARTY2"),
                        pickup = BuildParty("PICKUP"),
                        delivery = BuildParty("DELIVERY"),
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

                var syncedDocumentCount = 0;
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
                        is_forward = 0,
                    });
                    syncedDocumentCount++;
                }
                Logger.Info($"eBooking Submit documents synchronized. BookingNo={ebooking.bkg_consign_no}, SjcBookingNo={sjcBooking.bkg_consign_no}, DocumentCount={syncedDocumentCount}");
            }

            await MarkBookingSubmitted(ebooking);
            await RecordStatusActionAndQueueEmail(ebooking, "Submit");
            Logger.Info($"eBooking Submit completed. BookingNo={ebooking.bkg_consign_no}, Status=Submit");

            return new BookingSubmitOutput
            {
                Id = ebooking.Id,
                pk = ebooking.pk,
                bkg_consign_no = ebooking.bkg_consign_no,
                bkg_status = "Submit",
                active_status = GetActiveStatus("Submit"),
                can_save = false,
                can_submit = true,
            };
        }

        public async Task<BookingSiSubmitOutput> SiSubmit(BookingSubmitInput input)
        {
            if (input == null || input.Id <= 0 || string.IsNullOrWhiteSpace(input.pk))
            {
                throw new AppException("Booking id and pk are required.");
            }

            var ebooking = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                .FirstOrDefaultAsync(x =>
                    x.Id == input.Id &&
                    x.pk == input.pk &&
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
            var ebookingPartyAddresses = await _repositoryService.AddJobAddressRepository.GetAllReadonly()
                .Where(x => x.add_parent_id == ebooking.pk
                    && x.add_parent_table_code == "EBOOKING_BKG"
                    && x.add_is_active == 1)
                .ToListAsync();
            ADD_JOB_ADDRESS FindPartyAddress(string addressType) => ebookingPartyAddresses
                .FirstOrDefault(x => x.add_address_type == addressType);
            object BuildPartyFromAddress(string addressType)
            {
                var address = FindPartyAddress(addressType);
                return new
                {
                    code = address?.add_address_code,
                    name = address?.add_address_name,
                    contact = address?.add_contact,
                    address1 = address?.add_address1,
                    address2 = address?.add_address2,
                    address3 = address?.add_address3,
                    city = address?.add_city,
                    state = address?.add_state,
                    postal_code = address?.add_postal_code,
                    country = address?.add_country_code,
                    phone = address?.add_phone,
                    mobile = address?.add_mobile,
                    fax = address?.add_fax,
                    email = address?.add_email,
                };
            }
            if (input.doc_data != null)
            {
                BookingSiEditableDocDataHelper.Apply(docData, input.doc_data);
            }

            ApplySiEditableBookingFields(ebooking, input);

            var shipment = await _repositoryService.ShpShipmentRepository.GetAllReadonly()
                .Where(x => x.shp_is_cancelled == 0
                    && x.shp_ebooking_number == ebooking.bkg_consign_no)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
            var shipmentPackings = shipment == null
                ? new List<PAC_JOB_PACKING>()
                : await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                    .Where(x => x.pac_shp == shipment.pk && x.pac_is_active == 1)
                    .OrderBy(x => x.Id)
                    .ToListAsync();
            var useShipmentPackings = shipmentPackings.Count > 0;
            var containerUpdateCount = 0;
            List<PAC_JOB_PACKING> packings;
            if (useShipmentPackings)
            {
                packings = input.pac_list?.Count > 0
                    ? input.pac_list.Select(item => ObjectMapper.Map<PAC_JOB_PACKING>(item)).ToList()
                    : shipmentPackings;
            }
            else if (input.pac_list?.Count > 0)
            {
                await _repositoryService.PacJobPackingRepository.DeleteAsync(x => x.pac_bkg == ebooking.pk);
                packings = new List<PAC_JOB_PACKING>();
                foreach (var item in input.pac_list)
                {
                    var packing = ObjectMapper.Map<PAC_JOB_PACKING>(item);
                    packing.Id = 0;
                    packing.pk = Guid.NewGuid().ToString();
                    packing.pac_bkg = ebooking.pk;
                    packing.pac_is_active = 1;
                    await _repositoryService.PacJobPackingRepository.InsertAsync(packing);
                    packings.Add(packing);
                    containerUpdateCount++;
                }
            }
            else
            {
                packings = await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                    .Where(x => x.pac_bkg == ebooking.pk)
                    .OrderBy(x => x.Id)
                    .ToListAsync();
            }
            ValidateSiSubmitRequiredFields(ebooking, docData);
            if (input.doc_data != null)
            {
                await _repositoryService.EbookingJobDocDataRepository.UpdateAsync(docData);
            }
            await _repositoryService.EbookingBkgBookingRepository.UpdateAsync(ebooking);
            var isContainerMode = ebooking.bkg_transport_mode == "SEA" && ebooking.bkg_packing_mode == "FCL";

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

            if (string.IsNullOrWhiteSpace(deptPk)
                || string.IsNullOrWhiteSpace(companyPk)
                || string.IsNullOrWhiteSpace(branchPk))
            {
                throw new AppException($"No valid department mapping is configured for origin {ebooking.bkg_origin}.");
            }
            Logger.Info($"eBooking SI Submit started. BookingNo={ebooking.bkg_consign_no}, PackingSource={(useShipmentPackings ? "Shipment" : "Booking")}, PackingRows={packings.Count}, ContainerRowsSynchronized={containerUpdateCount}, DocDataPresent=true");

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
                                seal_number = x.pac_seal_num,
                                is_soc = x.pac_is_soc,
                                packages = x.pac_package_count,
                                gross_weight = x.pac_gross_weight,
                                gross_weight_uom = x.pac_weight_unit,
                                volume_weight = x.pac_volume_weight,
                                volume_weight_uom = x.pac_volume_weight_unit,
                                chargeable_weight = x.pac_chargeable_weight,
                                chargeable_weight_uom = x.pac_chargeable_weight_unit,
                                cbm = x.pac_actual_volume,
                                cbm_uom = x.pac_actual_volume_uom,
                                length = x.pac_length,
                                width = x.pac_width,
                                height = x.pac_height,
                                uom = x.pac_uom,
                                marks = x.pac_marks_and_numbers,
                                description = x.pac_description,
                                hs_code = x.pac_harmonised_code,
                                commodity = x.pac_commodity,
                                package_type = x.pac_pack_type,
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
                                gross_weight_uom = x.pac_weight_unit,
                                cbm = x.pac_actual_volume,
                                cbm_uom = x.pac_actual_volume_uom,
                                volume_weight = x.pac_volume_weight,
                                volume_weight_uom = x.pac_volume_weight_unit,
                                chargeable_weight = x.pac_chargeable_weight,
                                chargeable_weight_uom = x.pac_chargeable_weight_unit,
                                length = x.pac_length,
                                width = x.pac_width,
                                height = x.pac_height,
                                uom = x.pac_uom,
                                package_type = x.pac_pack_type,
                            }).ToArray()
                            : Array.Empty<object>(),
                        packages = ebooking.bkg_total_package_count,
                        package_type = ebooking.bkg_pack_type,
                        delivery_mode = ebooking.bkg_delivery_mode,
                        transport_mode = ebooking.bkg_transport_mode,
                        release_type = ebooking.bkg_release_type,
                        so_number = ebooking.bkg_so_number,
                        po_number = ebooking.bkg_po_number,
                        contract_number = ebooking.bkg_carrier_contract_number,
                        service_level = ebooking.bkg_service_level,
                        additional_terms = ebooking.bkg_additional_terms,
                        goods_value = ebooking.bkg_goods_value,
                        goods_value_currency = ebooking.bkg_goods_value_currency,
                        insurance_value = ebooking.bkg_insurance_value,
                        insurance_currency = ebooking.bkg_insurance_currency,
                        commodity = ebooking.bkg_commodity,
                        cargo_ready_date = ebooking.bkg_cargo_ready,
                        good_desc = docData.goods_description,
                        mark_no = docData.marks_nos,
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
                        cbm_uom = ebooking.bkg_unit_of_volume,
                        chargeable_weight = ebooking.bkg_actual_chargeable,
                        chargeable_weight_uom = ebooking.bkg_actual_chargeable_unit,
                        volume_weight = ebooking.bkg_volume_weight,
                        volume_weight_uom = ebooking.bkg_volume_weight_unit,
                        bkg_allow_bcn = ebooking.bkg_allow_bcn,
                        org_header_pk = ebooking.bkg_org_header_pk,
                        dept_pk = deptPk,
                        branch_pk = branchPk,
                        company_pk = companyPk,
                        shipper = new
                        {
                            code = docData.shipper_code,
                            name = docData.shipper_name,
                            contact = docData.shipper_contact,
                            address1 = docData.shipper_address1,
                            address2 = docData.shipper_address2,
                            address3 = docData.shipper_address3,
                            city = docData.shipper_city,
                            state = docData.shipper_state,
                            postal_code = docData.shipper_postal,
                            country = docData.shipper_country,
                            phone = docData.shipper_phone,
                            mobile = FindPartyAddress("SHIPPER")?.add_mobile,
                            fax = docData.shipper_fax,
                            email = docData.shipper_email,
                        },
                        consignee = new
                        {
                            code = docData.consignee_code,
                            name = docData.consignee_name,
                            contact = docData.consignee_contact,
                            address1 = docData.consignee_address1,
                            address2 = docData.consignee_address2,
                            address3 = docData.consignee_address3,
                            city = docData.consignee_city,
                            state = docData.consignee_state,
                            postal_code = docData.consignee_postal,
                            country = docData.consignee_country,
                            phone = docData.consignee_phone,
                            mobile = FindPartyAddress("CONSIGNEE")?.add_mobile,
                            fax = docData.consignee_fax,
                            email = docData.consignee_email,
                        },
                        notify_party = new
                        {
                            code = docData.np1_code,
                            name = docData.np1_name,
                            contact = docData.np1_contact,
                            address1 = docData.np1_address1,
                            address2 = docData.np1_address2,
                            address3 = docData.np1_address3,
                            city = docData.np1_city,
                            state = docData.np1_state,
                            postal_code = docData.np1_postal,
                            country = docData.np1_country,
                            phone = docData.np1_phone,
                            mobile = FindPartyAddress("NOTIFY_PARTY")?.add_mobile,
                            fax = docData.np1_fax,
                            email = docData.np1_email,
                        },
                        notify_party2 = new
                        {
                            code = docData.np2_code,
                            name = docData.np2_name,
                            contact = docData.np2_contact,
                            address1 = docData.np2_address1,
                            address2 = docData.np2_address2,
                            address3 = docData.np2_address3,
                            city = docData.np2_city,
                            state = docData.np2_state,
                            postal_code = docData.np2_postal,
                            country = docData.np2_country,
                            phone = docData.np2_phone,
                            mobile = FindPartyAddress("NOTIFY_PARTY2")?.add_mobile,
                            fax = docData.np2_fax,
                            email = docData.np2_email,
                        },
                        pickup = BuildPartyFromAddress("PICKUP"),
                        delivery = BuildPartyFromAddress("DELIVERY"),
                        status = "SI_Submit",
                        doc_data = ObjectMapper.Map<JobDocDataDtoOutput>(docData)
                    }
                }
            }, "Booking Completed");

            ebooking.bkg_status = "Booking Completed";
            await _repositoryService.EbookingBkgBookingRepository.UpdateAsync(ebooking);
            await RecordStatusActionAndQueueEmail(ebooking, "SI Submit");
            Logger.Info($"eBooking SI Submit completed. BookingNo={ebooking.bkg_consign_no}, Status=Booking Completed");

            return new BookingSiSubmitOutput
            {
                Id = ebooking.Id,
                pk = ebooking.pk,
                bkg_consign_no = ebooking.bkg_consign_no,
                bkg_status = ebooking.bkg_status,
                can_save = false,
                can_submit = false,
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

            var ebooking = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == input.Id
                    && x.pk == input.pk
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
  AND bkg_is_cancelled = 0;", new
            {
                status = "Cancel",
                cancel_reason = input.cancel_reason.Trim(),
                id = ebooking.Id,
                pk = ebooking.pk,
            });

            ebooking.bkg_status = "Cancel";

            return new BookingSubmitOutput
            {
                Id = ebooking.Id,
                pk = ebooking.pk,
                bkg_consign_no = ebooking.bkg_consign_no,
                bkg_status = ebooking.bkg_status,
                active_status = GetActiveStatus(ebooking.bkg_status),
            };
        }

        public async Task<BookingSubmitOutput> RequestModification(BookingRequestModificationInput input)
        {
            if (input == null || input.Id <= 0 || string.IsNullOrWhiteSpace(input.pk))
                throw new AppException("Booking id and pk are required.");

            using var uow = BeginBookingTransaction();
            var ebooking = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == input.Id && x.pk == input.pk
                    && x.bkg_is_cancelled == 0);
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

        private static bool IsSjcBookingBeforeAccept(string status) =>
            string.IsNullOrWhiteSpace(status)
            || IsBookingStatus(status, "Draft")
            || IsBookingStatus(status, "Submit");

        private static void ApplyActionPermissions(EbookingBkgBookingDtoOutput output, string linkedSjcStatus)
        {
            var canEdit = output.bkg_is_cancelled == 0
                && output.bkg_is_forward_registered == 0
                && IsSjcBookingBeforeAccept(linkedSjcStatus);
            var canSaveSi = output.bkg_is_cancelled == 0
                && IsBookingStatus(output.bkg_status, "Release");
            output.can_save = canSaveSi || canEdit && IsBookingStatus(output.bkg_status, "Draft");
            output.can_submit = canEdit
                && (IsBookingStatus(output.bkg_status, "Draft") || IsBookingStatus(output.bkg_status, "Submit"));
        }

        private static bool CanRequestModification(string status) =>
            IsBookingStatus(status, "Accept");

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
                    && !IsBookingStatus(linked.bkg_status, "Submit")))
                throw new AppException("The SJC booking cannot be edited. Request for Modification first.");
        }

        private async Task MarkBookingSubmitted(EBOOKING_BKG_BOOKING ebooking)
        {
            var linked = _repositoryService.BkgBookingRepository.GetAllReadonly()
                .Where(x => x.bkg_is_ebooking == 1 && x.bkg_ebooking_number == ebooking.bkg_consign_no);
            // Recheck in the UPDATE so an SJC conversion/acceptance during HTTP import cannot be overwritten.
            var updated = await _repositoryService.EbookingBkgBookingRepository.GetAll()
                .Where(x => x.Id == ebooking.Id && x.pk == ebooking.pk
                    && x.bkg_is_cancelled == 0
                    && x.bkg_is_forward_registered == 0
                    && (x.bkg_status.Trim().ToUpper() == "DRAFT" || x.bkg_status.Trim().ToUpper() == "SUBMIT")
                    && linked.Count() == 1
                    && linked.Any(b => b.bkg_is_cancelled == 0 && b.bkg_is_forward_registered == 0
                        && (b.bkg_status.Trim().ToUpper() == "DRAFT" || b.bkg_status.Trim().ToUpper() == "SUBMIT")))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.bkg_status, "Submit"));
            if (updated != 1)
                throw new AppException("The booking changed in SJC during submission. Reload the booking before continuing.");
        }

        private async Task SaveEbookingSiPackings(string ebookingPk, List<PacJobPackingCreateUpdateDtoInput> input)
        {
            if (input == null)
            {
                return;
            }

            await _repositoryService.PacJobPackingRepository.DeleteAsync(x => x.pac_e_bkg == ebookingPk);
            foreach (var item in input)
            {
                var siEntity = ObjectMapper.Map<PAC_JOB_PACKING>(item);
                siEntity.Id = 0;
                siEntity.pk = Guid.NewGuid().ToString();
                siEntity.pac_bkg = null;
                siEntity.pac_shp = null;
                siEntity.pac_e_bkg = ebookingPk;
                siEntity.pac_is_active = 1;
                await _repositoryService.PacJobPackingRepository.InsertAsync(siEntity);
            }
        }

        private async Task SaveEbookingSiAddresses(string ebookingPk, BookingSaveInput input)
        {
            await _appSqlServerRepository.ExecuteAsync(@"
DELETE FROM add_job_address
WHERE add_parent_id = @pk
  AND add_parent_table_code = 'EBOOKING_BKG'
  AND add_address_type IN ('SHIPPER', 'CONSIGNEE', 'PICKUP', 'NOTIFY_PARTY', 'NOTIFY_PARTY2')
", new { pk = ebookingPk });

            async Task SaveAddressRecord(AddJobAddressCreateUpdateDtoInput addJobInput, string addressType)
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
                addressEntity.add_parent_id = ebookingPk;
                addressEntity.add_parent_table_code = "EBOOKING_BKG";
                addressEntity.add_country_code = NormalizeInput(addJobInput.add_country_code)?.ToUpperInvariant();
                await _repositoryService.AddJobAddressRepository.InsertAndGetIdAsync(addressEntity);
            }

            await SaveAddressRecord(input.shipper, "SHIPPER");
            await SaveAddressRecord(input.consignee, "CONSIGNEE");
            await SaveAddressRecord(input.notify_party, "NOTIFY_PARTY");
            await SaveAddressRecord(input.notify_party2, "NOTIFY_PARTY2");
            await SaveAddressRecord(input.pickup, "PICKUP");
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

        private static void ValidateSiSubmitRequiredFields(EBOOKING_BKG_BOOKING ebooking, JOB_DOC_DATA docData)
        {
            var missingFields = new List<string>();
            void Require(string label, string value)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    missingFields.Add(label);
                }
            }
            void RequirePositive(string label, decimal? value)
            {
                if (!value.HasValue || value.Value <= 0)
                {
                    missingFields.Add(label);
                }
            }
            Require("Transport", ebooking.bkg_transport_mode);
            Require("Container", ebooking.bkg_packing_mode);
            RequirePositive("Gross Weight", ebooking.bkg_actual_weight);
            RequirePositive("CBM", ebooking.bkg_actual_volume);
            RequirePositive("No. of Package", ebooking.bkg_total_package_count.HasValue
                ? (decimal?)ebooking.bkg_total_package_count.Value
                : null);
            Require("Cargo Ready Date", ebooking.bkg_cargo_ready);
            Require("Commodity", ebooking.bkg_commodity);
            Require("Inco Term", ebooking.bkg_inco);
            Require("Freight Terms", ebooking.bkg_freight_terms);
            Require("Origin", docData.origin_code);
            Require("POL", docData.port_of_loading);
            Require("Destination", docData.destination_code);
            Require("POD", docData.port_of_discharge);
            Require("Vessel", docData.vessel_name);
            Require("ETD", docData.etd);
            Require("Voyage", docData.voyage_number);
            Require("ETA", docData.eta);

            if (missingFields.Count > 0)
            {
                throw new AppException($"Missing {string.Join(" and ", missingFields)}, SI cannot be submitted");
            }
        }

        private static void ApplySiEditableBookingFields(EBOOKING_BKG_BOOKING ebooking, BookingSaveInput input)
        {
            ebooking.bkg_actual_weight = input.bkg_actual_weight;
            ebooking.bkg_unit_of_weight = input.bkg_unit_of_weight;
            ebooking.bkg_actual_volume = input.bkg_actual_volume;
            ebooking.bkg_unit_of_volume = input.bkg_unit_of_volume;
            ebooking.bkg_volume_weight = input.bkg_volume_weight;
            ebooking.bkg_volume_weight_unit = input.bkg_volume_weight_unit;
            ebooking.bkg_actual_chargeable = input.bkg_actual_chargeable;
            ebooking.bkg_actual_chargeable_unit = input.bkg_actual_chargeable_unit;
            ebooking.bkg_total_package_count = input.bkg_total_package_count;
            ebooking.bkg_pack_type = input.bkg_pack_type;
            ebooking.bkg_pack_type_desc = input.bkg_pack_type_desc;
            ebooking.bkg_cargo_ready = input.bkg_cargo_ready;
            ebooking.bkg_release_type = input.bkg_release_type;
            ebooking.bkg_service_level = input.bkg_service_level;
            ebooking.bkg_delivery_mode = input.bkg_delivery_mode;
            ebooking.bkg_commodity = input.bkg_commodity;
            ebooking.bkg_po_number = input.bkg_po_number;
            ebooking.bkg_inco = input.bkg_inco;
            ebooking.bkg_freight_terms = input.bkg_freight_terms;
            ebooking.bkg_goods_value = input.bkg_goods_value;
            ebooking.bkg_goods_value_currency = input.bkg_goods_value_currency;
            ebooking.bkg_insurance_value = input.bkg_insurance_value;
            ebooking.bkg_insurance_currency = input.bkg_insurance_currency;
            ebooking.bkg_booking_reference = input.bkg_booking_reference;
            ebooking.bkg_additional_terms = input.bkg_additional_terms;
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
            var packings = await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                .Where(x => x.pac_bkg == ebooking.pk && x.pac_is_active == 1)
                .ToListAsync();
            var language = "en";
            if (AbpSession.UserId.HasValue)
            {
                language = await _settingManager.GetSettingValueForUserAsync(
                    "Abp.Localization.DefaultLanguageName",
                    new Abp.UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value)) ?? language;
            }

            var containerQuantityAndType = string.Join(
                " / ",
                packings
                    .Where(x => !string.IsNullOrWhiteSpace(x.pac_container_type))
                    .GroupBy(x => x.pac_container_type.Trim(), StringComparer.OrdinalIgnoreCase)
                    .Select(group =>
                    {
                        var quantity = group.Sum(x => x.pac_container_count ?? 0);
                        if (quantity <= 0)
                        {
                            quantity = group.Count();
                        }

                        return $"{quantity} X {group.Key}";
                    }));

            await _backgroundJobManager.EnqueueAsync<SendEbookingStatusEmailJob, SendEbookingStatusEmailJobArgs>(
                new SendEbookingStatusEmailJobArgs
                {
                    language = language,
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
                    sj_ref = sjcBooking?.bkg_consign_no ?? ebooking.bkg_consign_no,
                    po_number = ebooking.bkg_po_number,
                    port_of_loading = ebooking.bkg_load_port_name ?? ebooking.bkg_load_port,
                    port_of_discharge = ebooking.bkg_discharge_port_name ?? ebooking.bkg_discharge_port,
                    cargo_ready_date = ebooking.bkg_cargo_ready,
                    container_quantity_and_type = containerQuantityAndType,
                });
        }

        public async Task<BookingOcrNewBookingOutput> OcrNewBooking(string fileName, byte[] fileBytes, string contentType = null)
        {
            // OCR 结果用于预填充新 Booking，识别成功后允许用户直接编辑并保存。
            var output = new BookingOcrNewBookingOutput
            {
                can_save = true,
            };
            if (string.IsNullOrWhiteSpace(_facadeConfiguration.OCRUrl))
            {
                Logger.Warn("OCR API Not Configure.");
                throw new AppException("OCR Fail.");
            }

            var response = await _thirdPartyOCRApiClient.OCRAsync(_facadeConfiguration.OCRUrl, fileBytes, fileName, contentType: contentType);
            if (string.IsNullOrWhiteSpace(response))
            {
                throw new AppException("OCR Fail.");
            }

            var recognized = response.FromJsonString<BookingOcrNewBookingResponse>();
            if (recognized?.BookingSea == null)
            {
                throw new AppException("OCR Fail.");
            }

            var booking = recognized.BookingSea;
            if (booking.Shipper != null)
            {
                output.shipper = new AddJobAddressDtoOutput
                {
                    add_address_name = booking.Shipper.Name,
                    add_address1 = booking.Shipper.Address1,
                    add_address2 = booking.Shipper.Address2,
                    add_address3 = booking.Shipper.Address3,
                    add_city = booking.Shipper.City,
                    add_country_code = booking.Shipper.CountryCode,
                    add_email = booking.Shipper.Email,
                    add_fax = booking.Shipper.Fax,
                    add_phone = booking.Shipper.Phone,
                    add_postal_code = booking.Shipper.PostalCode,
                    add_state = booking.Shipper.State,
                    add_address_type = "SHIPPER",
                };
            }

            if (booking.Consignee != null)
            {
                output.consignee = new AddJobAddressDtoOutput
                {
                    add_address_name = booking.Consignee.Name,
                    add_address1 = booking.Consignee.Address1,
                    add_address2 = booking.Consignee.Address2,
                    add_address3 = booking.Consignee.Address3,
                    add_city = booking.Consignee.City,
                    add_country_code = booking.Consignee.CountryCode,
                    add_email = booking.Consignee.Email,
                    add_fax = booking.Consignee.Fax,
                    add_phone = booking.Consignee.Phone,
                    add_postal_code = booking.Consignee.PostalCode,
                    add_state = booking.Consignee.State,
                    add_address_type = "CONSIGNEE",
                };
            }

            if (booking.NotifyParty != null)
            {
                output.notify_party = new AddJobAddressDtoOutput
                {
                    add_address_name = booking.NotifyParty.Name,
                    add_address1 = booking.NotifyParty.Address1,
                    add_address2 = booking.NotifyParty.Address2,
                    add_address3 = booking.NotifyParty.Address3,
                    add_city = booking.NotifyParty.City,
                    add_country_code = booking.NotifyParty.CountryCode,
                    add_email = booking.NotifyParty.Email,
                    add_fax = booking.NotifyParty.Fax,
                    add_phone = booking.NotifyParty.Phone,
                    add_postal_code = booking.NotifyParty.PostalCode,
                    add_state = booking.NotifyParty.State,
                    add_address_type = "NOTIFY_PARTY",
                };
            }

            if (int.TryParse(booking.NoOfPkgs, out var packageCount))
            {
                output.bkg_total_package_count = packageCount;
            }

            output.bkg_transport_mode = "SEA";
            if (!string.IsNullOrWhiteSpace(booking.FreightTerms))
            {
                output.bkg_freight_terms = booking.FreightTerms.Equals("prepaid", StringComparison.OrdinalIgnoreCase)
                    ? "PP"
                    : "CC";
            }

            output.bkg_goods_description = booking.DescriptionOfGoods;
            if (booking.PlaceOfReceipt != null)
            {
                output.bkg_place_of_receipt = booking.PlaceOfReceipt.UnlocCode;
                output.bkg_place_of_receipt_name = booking.PlaceOfReceipt.Name;
                output.bkg_origin = booking.PlaceOfReceipt.UnlocCode;
                output.bkg_origin_name = booking.PlaceOfReceipt.Name;
            }

            if (booking.PortOfLoading != null)
            {
                output.bkg_load_port = booking.PortOfLoading.UnlocCode;
                output.bkg_load_port_name = booking.PortOfLoading.Name;
                if (string.IsNullOrWhiteSpace(output.bkg_origin))
                {
                    output.bkg_origin = booking.PortOfLoading.UnlocCode;
                    output.bkg_origin_name = booking.PortOfLoading.Name;
                }
            }

            if (booking.PortOfDischarge != null)
            {
                output.bkg_discharge_port = booking.PortOfDischarge.UnlocCode;
                output.bkg_discharge_port_name = booking.PortOfDischarge.Name;
                output.bkg_destination = booking.PortOfDischarge.UnlocCode;
                output.bkg_destination_name = booking.PortOfDischarge.Name;
            }

            if (booking.PortOfDelivery != null)
            {
                output.bkg_place_of_delivery = booking.PortOfDelivery.UnlocCode;
                output.bkg_place_of_delivery_name = booking.PortOfDelivery.Name;
                if (string.IsNullOrWhiteSpace(output.bkg_destination))
                {
                    output.bkg_destination = booking.PortOfDelivery.UnlocCode;
                    output.bkg_destination_name = booking.PortOfDelivery.Name;
                }
            }

            if (decimal.TryParse(booking.Cbm, out var cbm))
            {
                output.bkg_actual_volume = cbm;
            }

            output.bkg_unit_of_volume = "M3";
            if (decimal.TryParse(booking.GrossWeight, out var grossWeight))
            {
                output.bkg_actual_weight = grossWeight;
            }

            output.bkg_unit_of_weight = booking.GrossWeightUnit;
            if (booking.CargoDetails != null && booking.CargoDetails.Any())
            {
                output.bkg_packing_mode = "LCL";
                var index = 0;
                foreach (var cargo in booking.CargoDetails)
                {
                    index++;
                    output.pac_list.Add(new PacJobPackingDtoOutput
                    {
                        Id = index,
                        pac_description = cargo.Description,
                        pac_gross_weight = decimal.TryParse(cargo.GrossWeight, out var cargoWeight) ? cargoWeight : null,
                        pac_weight_unit = cargo.GrossWeightUnit,
                        pac_marks_and_numbers = cargo.MarksAndNumbers,
                        pac_actual_volume = decimal.TryParse(cargo.MeasurementCbm, out var cargoVolume) ? cargoVolume : null,
                        pac_uom = "M3",
                        pac_pack_type = string.IsNullOrWhiteSpace(cargo.PackageType)
                            ? null
                            : cargo.PackageType.ToUpperInvariant().Replace("(S)", string.Empty),
                        pac_package_count = int.TryParse(cargo.Quantity, out var cargoCount) ? cargoCount : null,
                    });
                }
            }

            return output;
        }

        private async Task<string> GetRequiredOrgHeaderPkForQueryPage()
        {
            var session = await _sessionManager.UserSession();
            return session?.org_header_pk;
        }
    }
}
