// using Abp.Extensions;
// using Abp.Json;
// using Abp.Runtime.Caching;
// using Abp.Timing;
// using Dapper;
// using Facade;
// using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
// using SjcEBooking.Application.Booking.Dto;
// using SjcEBooking.Application.Consol;
// using SjcEBooking.Application.Consol.Dto;
// using SjcEBooking.Application.Organization;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.ThirdPartyClient;
// using SjcEBooking.DomainService.Authorization.Session;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Sequence;
// using SjcEBooking.DomainService.Share;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.Data.Common;
// using System.Linq;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Booking
// {
//     public class BookingApplication : SjcEBookingApplicationBase, IBookingApplication
//     {
//         private readonly IAppSqlServerRepository _appSqlServerRepository;
//         private readonly IRepositoryService _repositoryService;
//         private readonly ICacheManager _cacheManager;
//         private readonly ISessionManager _sessionManager;
//         private readonly IConConsolApplication _conConsolApplication;
//         private readonly IOrganizationApplication _organizationApplication;
//         private readonly ThirdPartyOCRApiClient _thirdPartyOCRApiClient;
//         private readonly IFacadeConfiguration _facadeConfiguration;
//         private readonly ISequenceService _sequenceService;
//         public BookingApplication(
//             IAppSqlServerRepository appSqlServerRepository,
//             IRepositoryService repositoryService,
//             ICacheManager cacheManager,
//             ISessionManager sessionManager,
//             IConConsolApplication conConsolApplication,
//             ThirdPartyOCRApiClient thirdPartyOCRApiClient,
//             IFacadeConfiguration facadeConfiguration,
//             ISequenceService sequenceService,
//             IOrganizationApplication organizationApplication
//             )
//         {
//             _appSqlServerRepository = appSqlServerRepository;
//             _repositoryService = repositoryService;
//             _cacheManager = cacheManager;
//             _sessionManager = sessionManager;
//             _conConsolApplication = conConsolApplication;
//             _thirdPartyOCRApiClient = thirdPartyOCRApiClient;
//             _facadeConfiguration = facadeConfiguration;
//             _sequenceService = sequenceService;
//             _organizationApplication = organizationApplication;
//         }

//         private static string TblBuildWhere(List<BookingTblInputDto> filters, Dapper.DynamicParameters dp)
//         {
//             var parts = new List<string>();

//             Func<string, string> MapOp = (op) =>
//             {
//                 return op switch
//                 {
//                     "=" => "=",
//                     ">" => ">",
//                     "<" => "<",
//                     ">=" => ">=",
//                     "<=" => "<=",
//                     "Contain" => "LIKE",
//                     "Not Contain" => "NOT LIKE",
//                     _ => "="
//                 };
//             };

//             foreach (var item in filters)
//             {
//                 if (string.IsNullOrWhiteSpace(item.key))
//                 {
//                     continue;
//                 }
//                 if (item.key == "id")
//                 {
//                     // 暂时 不用 id 取值
//                     continue;
//                 }
//                 if (item.op == "between")
//                 {
//                     if (!string.IsNullOrWhiteSpace(item.start))
//                     {
//                         var paramNameStart = $"@p{dp.ParameterNames.Count()}";
//                         if (item.key == "bkg_etd")
//                         {
//                             parts.Add($" AND CAST(t.bkg_etd AS DATETIME2) >= CAST({paramNameStart} AS DATETIME2) ");
//                         }
//                         else
//                         {
//                             parts.Add($" AND t.{item.key} >= {paramNameStart} ");
//                         }
//                         dp.Add(paramNameStart, item.start);
//                     }
//                     if (!string.IsNullOrWhiteSpace(item.end))
//                     {
//                         var paramNameEnd = $"@p{dp.ParameterNames.Count()}";
//                         if (item.key == "bkg_etd")
//                         {
//                             parts.Add($" AND CAST(t.bkg_etd AS DATETIME2) < DATEADD(DAY, 1, CAST({paramNameEnd} AS DATETIME2)) ");
//                         }
//                         else
//                         {
//                             parts.Add($" AND t.{item.key} <= {paramNameEnd}");
//                         }
//                         dp.Add(paramNameEnd, item.end);
//                     }
//                 }
//                 else
//                 {
//                     if (string.IsNullOrWhiteSpace(item.val))
//                     {
//                         continue;
//                     }
//                     var val = item.val.Trim();
//                     var paramName = $"@p{dp.ParameterNames.Count()}";
//                     var isContain = item.op == "Contain" || item.op == "Not Contain";
//                     parts.Add($" AND t.{item.key} {MapOp(item.op)} {paramName}");
//                     dp.Add(paramName, isContain ? $"%{val}%" : val);
//                 }
//             }

//             return string.Join(" ", parts);
//         }
//         public async Task<BookingTblOutput> Tbl(BookingTblInput input)
//         {
//             var output = new BookingTblOutput();
//             var userSession = await _sessionManager.UserSession();
//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;
//             var userBranchPk = userSession?.branch_pk;
//             var jobBranchPks = userSession.branch_list.Select(a => a.branch_pk);
//             if (jobBranchPks.Any())
//             {
//                 whereIf += @"
//  AND EXISTS (
//     SELECT
//       1
//     FROM
//       job_job t1
//     WHERE
//       1 = 1
//       AND t1.job_is_active = 1
//       AND t1.job_parent_table_code = 'BKG'
//       AND t1.job_parent_id = t.pk
//       AND t1.job_branch IN @branchPks
//   )
// ";
//                 dp.Add("branchPks", jobBranchPks.ToArray());
//             }
//             else
//             {
//                 return output;
//             }

//             whereIf += TblBuildWhere(input.filters, dp);

//             var sql = @$"
// SELECT
//   t.*,
//  s1.add_address_name AS shipper_name,
//  s2.add_address_name AS consignee_name
// FROM
//   bkg_booking t
// OUTER APPLY (
//     SELECT TOP 1 a1.add_address_name
//     from add_job_address a1 where a1.add_parent_id = t.pk
//   AND a1.add_parent_table_code = 'BKG'
//   AND a1.add_is_active = 1
//   AND a1.add_address_type = 'SHIPPER'
// ) s1 
// OUTER APPLY (
//     SELECT TOP 1 a1.add_address_name
//     from add_job_address a1 where a1.add_parent_id = t.pk
//   AND a1.add_parent_table_code = 'BKG'
//   AND a1.add_is_active = 1
//   AND a1.add_address_type = 'CONSIGNEE'
// ) s2
// WHERE
//   1 = 1
//   AND t.bkg_is_cancelled = 0
//   {whereIf}
// ";
//             if (input.filters.Any(a => a.key == "pk" && !string.IsNullOrWhiteSpace(a.val)))
//             {
//                 // 查找明细
//                 sql = @$"
// SELECT t.*
// FROM bkg_booking t
// where 1 = 1
//     AND t.bkg_is_cancelled = 0
//     {whereIf}
// ";
//             }
//             var orderBy = @"ORDER BY t.id desc";

//             var totalSql = @$"
// SELECT COUNT(1)
// FROM bkg_booking t
// where 1 = 1
//     AND t.bkg_is_cancelled = 0
//     {whereIf}
// ";
//             var pageSql = @$"
// {sql}
// {orderBy}
// OFFSET {input.SkipCount} ROWS FETCH NEXT {input.MaxResultCount} ROWS ONLY
// ";
//             var total = 0;
//             var list = new List<BookingTblOutputDto>();
//             using (var multi = await _appSqlServerRepository.QueryMultipleAsync($@"
// {totalSql};
// {pageSql}             
// ", dp))
//             {
//                 var _total = await multi.ReadFirstAsync<int>();
//                 var _list = await multi.ReadAsync<BookingTblOutputDto>();

//                 total = _total;
//                 list = _list.AsList();
//             }

//             if (input.filters.Any(a => a.key == "pk" && !string.IsNullOrWhiteSpace(a.val)))
//             {
//                 var pk_list = list.Select(a => a.pk).Distinct().ToArray();
//                 var addrs = new List<AddJobAddressDtoOutput>();
//                 var packings = new List<PacJobPackingDtoOutput>();
//                 var job_list = new List<JobJobDtoOutput>();

//                 if (pk_list.Length > 0)
//                 {
//                     var mmSql = @"
// SELECT t.*
// FROM add_job_address t
// where 1 = 1
//     AND t.add_is_active = 1
//     AND t.add_parent_table_code ='BKG'
//     AND t.add_parent_id in @pks;

// SELECT t.*
// FROM pac_job_packing t
// where 1 = 1
//     AND t.pac_is_active = 1
//     AND t.pac_bkg IN @pks 
// ";
//                     var dp2 = new Dapper.DynamicParameters();
//                     dp2.Add("pks", pk_list);
//                     if (!string.IsNullOrWhiteSpace(userBranchPk))
//                     {
//                         mmSql += @"
// SELECT t.*
// FROM job_job t
// where 1 = 1
// AND t.job_is_active = 1
//     AND t.job_parent_table_code ='BKG'
//     AND t.job_branch = @job_branch
//     AND t.job_parent_id in @pks;
// ";
//                         dp2.Add("job_branch", userBranchPk);
//                     }
//                     using (var multi = await _appSqlServerRepository.QueryMultipleAsync(mmSql, dp2))
//                     {
//                         var _list1 = await multi.ReadAsync<AddJobAddressDtoOutput>();
//                         var _list2 = await multi.ReadAsync<PacJobPackingDtoOutput>();

//                         addrs = _list1.AsList();
//                         packings = _list2.AsList();


//                         if (!string.IsNullOrWhiteSpace(userBranchPk))
//                         {
//                             var _job = await multi.ReadAsync<JobJobDtoOutput>();
//                             job_list = _job.AsList();
//                         }
//                     }
//                 }
//                 foreach (var ll in list)
//                 {
//                     if (addrs.Any(a => a.add_address_type == "SHIPPER"))
//                     {
//                         ll.shipper = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                             && a.add_parent_table_code == "BKG"
//                             && a.add_address_type == "SHIPPER");
//                         ll.shipper_name = ll.shipper?.add_address_name;
//                     }
//                     if (addrs.Any(a => a.add_address_type == "CONSIGNEE"))
//                     {
//                         ll.consignee = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                             && a.add_parent_table_code == "BKG"
//                             && a.add_address_type == "CONSIGNEE");
//                         ll.consignee_name = ll.consignee?.add_address_name;
//                     }
//                     if (addrs.Any(a => a.add_address_type == "NOTIFY_PARTY"))
//                     {
//                         ll.notify_party = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                             && a.add_parent_table_code == "BKG"
//                             && a.add_address_type == "NOTIFY_PARTY");
//                     }
//                     if (addrs.Any(a => a.add_address_type == "PICKUP"))
//                     {
//                         ll.pickup = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                             && a.add_parent_table_code == "BKG"
//                             && a.add_address_type == "PICKUP");
//                     }
//                     if (addrs.Any(a => a.add_address_type == "DELIVERY"))
//                     {
//                         ll.delivery = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                             && a.add_parent_table_code == "BKG"
//                             && a.add_address_type == "DELIVERY");
//                     }

//                     ll.pac_list = packings.Where(a => a.pac_bkg == ll.pk).ToList();

//                     var job = job_list.FirstOrDefault(a => a.job_parent_table_code == "BKG"
//                             && a.job_parent_id == ll.pk);
//                     ll.job = job;
//                 }
//             }

//             output.TotalCount = total;
//             output.Items = list;
//             return output;
//         }

//         public async Task<BookingQueryOrgAddressOutput> QueryOrgAddress(BookingQueryOrgAddressInput input)
//         {
//             var output = new BookingQueryOrgAddressOutput();
//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;
//             if (!string.IsNullOrWhiteSpace(input.query))
//             {
//                 whereIf += " AND (UPPER(r.code) = UPPER(@query) OR UPPER(r.company_name) LIKE UPPER(@queryLike) or UPPER(t.org_full_name) LIKE UPPER(@queryLike)) ";
//                 dp.Add("query", input.query.Trim());
//                 dp.Add("queryLike", $"%{input.query.Trim()}%");
//             }
//             if (input.address_type == "SHIPPER")
//             {
//                 whereIf += " AND t.org_is_consignor = 1 ";
//             }
//             else if (input.address_type == "CONSIGNEE")
//             {
//                 whereIf += " AND t.org_is_consignee = 1 ";
//             }
//             else
//             {
//                 // ALL
//             }
//             var lookup = new Dictionary<long, BookingQueryOrgAddressDto>();
//             await _appSqlServerRepository.QueryAsync<BookingQueryOrgAddressDto, OrgContactDtoOutput, BookingQueryOrgAddressDto>(@$" 
// SELECT TOP 100
//     t.org_full_name,
//     t.org_code,
//     r.*,
//     c.*
// FROM org_header t
//     INNER JOIN org_address r on r.org_header = t.pk and r.is_active = 1
//     left join org_contact c on t.pk = c.org_header and c.is_active = 1
// WHERE 1 = 1
//     AND t.org_is_active = 1
//     AND r.address_type = 'OFC'
//     {whereIf}
// ORDER BY r.CreationTime DESC
// ",
//         (addr, cont) =>
//         {
//             if (!lookup.TryGetValue(addr.Id, out var cached))
//             {
//                 cached = addr;
//                 cached.contacts = new List<OrgContactDtoOutput>();
//                 lookup.Add(addr.Id, cached);
//             }

//             if (cont != null)
//                 cached.contacts.Add(cont);

//             return cached;
//         },
//         dp, splitOn: "Id");
//             output.list = lookup.Values.ToList(); ;
//             return output;
//         }
//         public async Task<BookingSaveOutput> Save(BookingSaveInput input)
//         {
//             input ??= new BookingSaveInput();
//             input.shipper ??= new AddJobAddressCreateUpdateDtoInput();
//             input.consignee ??= new AddJobAddressCreateUpdateDtoInput();
//             input.notify_party ??= new AddJobAddressCreateUpdateDtoInput();
//             input.pickup ??= new AddJobAddressCreateUpdateDtoInput();
//             input.delivery ??= new AddJobAddressCreateUpdateDtoInput();

//             input.pac_list ??= new List<PacJobPackingCreateUpdateDtoInput>();
//             input.job ??= new JobJobCreateUpdateDtoInput();

//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             {
//                 throw new AppException(L("UserBranchNotFound"));
//             }

//             if (string.IsNullOrWhiteSpace(userSession?.company_pk))
//             {
//                 throw new AppException(L("UserCompanyNotFound"));
//             }
//             if (string.IsNullOrWhiteSpace(userSession?.branch_internal_code))
//             {
//                 throw new AppException(L("BranchInternalCodeNotFound"));
//             }

//             #region 入参验证
//             if (string.IsNullOrWhiteSpace(input.shipper?.add_address_name))
//             {
//                 throw new AppException("Shipper Name is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.consignee?.add_address_name))
//             {
//                 throw new AppException("Consignee Name is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.bkg_transport_mode))
//             {
//                 throw new AppException("Transport Mode is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.bkg_origin))
//             {
//                 throw new AppException("Origin is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.bkg_destination))
//             {
//                 throw new AppException("Destination is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.bkg_load_port))
//             {
//                 throw new AppException("Load Port is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.bkg_cargo_ready))
//             {
//                 throw new AppException("Cargo Ready Date is not null.");
//             }
//             if (input.bkg_actual_weight.HasValue)
//             {
//                 if (!IsTestDecimal(input.bkg_actual_weight.Value.ToString()))
//                 {
//                     throw new AppException("Gross Weight is incorrect.");
//                 }
//             }
//             else
//             {
//                 // 不能为空
//                 throw new AppException("Gross Weight is incorrect.");
//             }
//             if (input.bkg_actual_volume.HasValue)
//             {
//                 if (!IsTestDecimal(input.bkg_actual_volume.Value.ToString()))
//                 {
//                     throw new AppException("CBM is incorrect.");
//                 }
//             }
//             else
//             {
//                 // 不能为空
//                 throw new AppException("CBM is incorrect.");
//             }
//             if (input.bkg_volume_weight.HasValue)
//             {
//                 if (!IsTestDecimal(input.bkg_volume_weight.Value.ToString()))
//                 {
//                     throw new AppException("Volume Weight is incorrect.");
//                 }
//             }
//             if (input.bkg_actual_chargeable.HasValue)
//             {
//                 if (!IsTestDecimal(input.bkg_actual_chargeable.Value.ToString()))
//                 {
//                     throw new AppException("Chargeable Weight is incorrect.");
//                 }
//             }
//             if (input.bkg_total_package_count.HasValue)
//             {
//                 if (!IsTestInt(input.bkg_total_package_count.Value.ToString()))
//                 {
//                     throw new AppException("No. of Package is incorrect.");
//                 }
//             }
//             else
//             {
//                 // 不能为空
//                 throw new AppException("No. of Package is incorrect.");
//             }
//             if (string.IsNullOrWhiteSpace(input.bkg_inco))
//             {
//                 throw new AppException("Inco Term is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.bkg_commodity))
//             {
//                 throw new AppException("Commodity is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.bkg_goods_description))
//             {
//                 throw new AppException("Good Desc. is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.bkg_marks_nos))
//             {
//                 throw new AppException("Marks & No. is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.bkg_freight_terms))
//             {
//                 throw new AppException("Freight Terms is not null.");
//             }

//             if (input.bkg_transport_mode == "SEA" && input.bkg_packing_mode == "FCL")
//             {
//                 if (!input.pac_list.Any())
//                 {
//                     throw new AppException("Container list not null.");
//                 }

//                 if (input.pac_list.Any(a => string.IsNullOrWhiteSpace(a.pac_container_type)))
//                 {
//                     throw new AppException("Container Type is not null.");
//                 }
//                 if (input.pac_list.Any(a => !a.pac_container_count.HasValue))
//                 {
//                     // 必填
//                     throw new AppException("Container Count is incorrect.");
//                 }

//                 if (input.pac_list.Any(a => !IsTestInt(a.pac_container_count?.ToString())))
//                 {
//                     throw new AppException("Container Count is incorrect.");
//                 }
//                 #region  不必填
//                 if (input.pac_list.Any(a => !IsTestInt(a.pac_package_count?.ToString())))
//                 {
//                     throw new AppException("No of Package is incorrect.");
//                 }
//                 if (input.pac_list.Any(a => !IsTestDecimal(a.pac_gross_weight?.ToString())))
//                 {
//                     throw new AppException("Gross Weight is incorrect.");
//                 }
//                 if (input.pac_list.Any(a => !IsTestDecimal(a.pac_actual_volume?.ToString())))
//                 {
//                     throw new AppException("Volume is incorrect.");
//                 }
//                 #endregion
//             }
//             else
//             {
//                 if (!input.pac_list.Any())
//                 {
//                     throw new AppException("Loose list not null.");
//                 }

//                 if (input.pac_list.Any(a => !IsTestInt(a.pac_package_count?.ToString())))
//                 {
//                     throw new AppException("No of Package is incorrect.");
//                 }
//                 if (input.pac_list.Any(a => string.IsNullOrWhiteSpace(a.pac_pack_type)))
//                 {
//                     throw new AppException("Package Type is not null.");
//                 }
//                 if (input.pac_list.Any(a => !IsTestDecimal(a.pac_gross_weight?.ToString())))
//                 {
//                     throw new AppException("Gross Wt is incorrect.");
//                 }
//                 if (input.pac_list.Any(a => !IsTestDecimal(a.pac_actual_volume?.ToString())))
//                 {
//                     throw new AppException("Volume is incorrect.");
//                 }
//             }
//             #endregion

//             var bookingId = input.Id;
//             string bookingPk = string.Empty;
//             string bkg_consign_no = string.Empty;
//             if (input.Id > 0)
//             {
//                 var entity = _repositoryService.BkgBookingRepository.GetAll()
//                     .FirstOrDefault(a => a.Id == input.Id);
//                 if (entity == null)
//                 {
//                     throw new Exception($"Booking id {bookingId} not found.");
//                 }
//                 if (entity.bkg_is_forward_registered == 1)
//                 {
//                     throw new AppException($"Booking {entity.bkg_consign_no} is locked.");
//                 }
//                 bookingPk = entity.pk;
//                 bookingId = entity.Id;

//                 ObjectMapper.Map(input, entity);

//                 bkg_consign_no = entity.bkg_consign_no;
//                 await _repositoryService.BkgBookingRepository.UpdateAsync(entity);

//                 #region  Update Job
//                 if (!string.IsNullOrWhiteSpace(input.job.pk))
//                 {
//                     if (!string.IsNullOrWhiteSpace(input.job.job_direction))
//                     {
//                         // 更新 job_direction
//                         var job_job = await _repositoryService.JobJobRepository
//                             .FirstOrDefaultAsync(a => a.pk == input.job.pk);
//                         job_job.job_direction = input.job.job_direction;
//                         await _repositoryService.JobJobRepository.UpdateAsync(job_job);
//                     }
//                 }
//                 #endregion
//             }
//             else
//             {
//                 var sequence = await _sequenceService.GenerateAsync("BKG");
//                 bkg_consign_no = sequence;
//                 input.bkg_consign_no = bkg_consign_no; // 自动生成 booking number
//                 input.pk = Guid.NewGuid().ToString();
//                 bookingPk = input.pk;
//                 input.bkg_phase = "ALL";
//                 input.bkg_shipment_status = "CNF";

//                 var entity = ObjectMapper.Map<BKG_BOOKING>(input);
//                 entity.Id = await _repositoryService.BkgBookingRepository.InsertAndGetIdAsync(entity);
//                 bookingId = entity.Id;

//                 // 只在第一次保存时，判断 进口还是出口
//                 #region  JOB
//                 {
//                     var direction = await _sequenceService.ResolveImportExportType(input.bkg_origin);
//                     if (!string.IsNullOrWhiteSpace(input.job.job_direction))
//                     {
//                         direction = input.job.job_direction;
//                     }
//                     var jobEntity = ObjectMapper.Map<JOB_JOB>(new JobJobCreateUpdateDtoInput
//                     {
//                         job_is_active = 1,
//                         job_direction = direction,
//                         job_job_num = input.bkg_consign_no, // 与 booking bkg_consign_no 保持一致
//                         // 如果 Booking 不是從 eBookinig 保存过來的, 那獲取用戶登錄的 公司 / 分公司 / 部門等信息
//                         job_branch = userSession.branch_pk,
//                         job_company = userSession.company_pk,
//                         job_department = userSession.dept_pk,
//                         job_status = "WRK",
//                         job_open_date = "",
//                         job_close_date = "",

//                         job_parent_id = bookingPk,
//                         job_parent_table_code = "BKG"
//                     });
//                     jobEntity.Id = await _repositoryService.JobJobRepository.InsertAndGetIdAsync(jobEntity);
//                 }
//                 #endregion
//             }

//             #region  JOB ADDRESS 
//             {
//                 await _appSqlServerRepository.ExecuteAsync(@"
// DELETE FROM add_job_address
// WHERE add_parent_id = @bookingPk
//   AND add_parent_table_code = 'BKG'
//   AND add_address_type IN ('SHIPPER', 'CONSIGNEE', 'NOTIFY_PARTY', 'PICKUP', 'DELIVERY')
// ", new { bookingPk });

//                 async Task SaveAddressRecord(string bookingPk, AddJobAddressCreateUpdateDtoInput addJobInput, string addressType)
//                 {
//                     if (string.IsNullOrWhiteSpace(addJobInput.add_address_name)
//                             && string.IsNullOrWhiteSpace(addJobInput.add_address1)
//                             && string.IsNullOrWhiteSpace(addJobInput.add_address2)
//                             && string.IsNullOrWhiteSpace(addJobInput.add_address3))
//                     {
//                         return;
//                     }

//                     if (string.IsNullOrWhiteSpace(addJobInput.add_address_code))
//                     {
//                         if (addressType == "SHIPPER" || addressType == "CONSIGNEE")
//                         {
//                             // 自动创建临时公司地址
//                             var orgAddr = await _organizationApplication.SaveOrgAddress(new Organization.Dto.OrganizationSaveOrgAddressInput()
//                             {
//                                 address_type = addressType,
//                                 address1 = addJobInput.add_address1,
//                                 address2 = addJobInput.add_address2,
//                                 address3 = addJobInput.add_address3,
//                                 company_name = addJobInput.add_address_name,
//                                 city = addJobInput.add_city,
//                                 contact = addJobInput.add_contact,
//                                 country_code = addJobInput.add_country_code,
//                                 email = addJobInput.add_email,
//                                 fax = addJobInput.add_fax,
//                                 mobile = addJobInput.add_mobile,
//                                 phone = addJobInput.add_phone,
//                                 port_code = addJobInput.add_port_code,
//                                 postal_code = addJobInput.add_postal_code,
//                                 state = addJobInput.add_state,
//                             });
//                             addJobInput.add_address_code = orgAddr.address.code;
//                         }
//                     }

//                     addJobInput.Id = 0;
//                     var addressEntity = ObjectMapper.Map<ADD_JOB_ADDRESS>(addJobInput);
//                     addressEntity.add_address_type = addressType;
//                     addressEntity.add_is_active = 1;
//                     addressEntity.add_parent_id = bookingPk;
//                     addressEntity.add_parent_table_code = "BKG";
//                     addressEntity.add_country_code = NormalizeInput(addJobInput.add_country_code)?.ToUpperInvariant();
//                     await _repositoryService.AddJobAddressRepository.InsertAndGetIdAsync(addressEntity);
//                 }
//                 // shipper  
//                 if (!string.IsNullOrWhiteSpace(input.shipper.add_address_name))
//                 {
//                     await SaveAddressRecord(bookingPk, input.shipper, "SHIPPER");
//                 }
//                 // consignee 
//                 if (!string.IsNullOrWhiteSpace(input.consignee.add_address_name))
//                 {
//                     await SaveAddressRecord(bookingPk, input.consignee, "CONSIGNEE");
//                 }
//                 // pickup 
//                 if (!string.IsNullOrWhiteSpace(input.pickup.add_address_name))
//                 {
//                     await SaveAddressRecord(bookingPk, input.pickup, "PICKUP");
//                 }
//                 // delivery 
//                 if (!string.IsNullOrWhiteSpace(input.delivery.add_address_name))
//                 {
//                     await SaveAddressRecord(bookingPk, input.delivery, "DELIVERY");
//                 }
//                 // notify_party 
//                 if (!string.IsNullOrWhiteSpace(input.notify_party.add_address_name))
//                 {
//                     await SaveAddressRecord(bookingPk, input.notify_party, "NOTIFY_PARTY");
//                 }
//             }
//             #endregion 
//             #region  CTR_CONTAINER or PAC_JOB_PACKING
//             {
//                 await _appSqlServerRepository.ExecuteAsync(@"
// DELETE FROM ctr_container 
// WHERE ctr_booking = @bookingPk
// ", new { bookingPk });

//                 await _appSqlServerRepository.ExecuteAsync(@"
// DELETE FROM pac_job_packing 
// WHERE pac_bkg = @bookingPk
// ", new { bookingPk });

//                 foreach (var item in input.pac_list)
//                 {
//                     item.Id = 0;
//                     item.pac_is_active = 1;
//                     item.pac_bkg = bookingPk;
//                     item.pac_shp = null;
//                     item.pac_ref_number = bkg_consign_no;

//                     var packingEntity = ObjectMapper.Map<PAC_JOB_PACKING>(item);
//                     await _repositoryService.PacJobPackingRepository.InsertAndGetIdAsync(packingEntity);
//                 }
//             }
//             #endregion
//             return new BookingSaveOutput
//             {
//                 Id = bookingId,
//                 pk = bookingPk,
//                 bkg_consign_no = bkg_consign_no
//             };
//         }

//         public async Task<BookingConvertToShipmentOutput> ConvertToShipment(BookingConvertToShipmentInput input)
//         {
//             var output = new BookingConvertToShipmentOutput();
//             var booking = _repositoryService.BkgBookingRepository.GetAll()
//                 .FirstOrDefault(a => a.Id == input.Id && a.pk == input.pk);
//             if (booking == null)
//             {
//                 throw new AppException($"Booking id {input.Id} not found.");
//             }
//             if (string.IsNullOrWhiteSpace(booking.bkg_so_number))
//             {
//                 throw new Exception("SO Number can not null");
//             }
//             if (string.IsNullOrWhiteSpace(booking.bkg_po_number))
//             {
//                 throw new Exception("Po Number can not null");
//             }
//             if (string.IsNullOrWhiteSpace(booking.bkg_etd))
//             {
//                 throw new Exception("ETD can not null");
//             }
//             if (string.IsNullOrWhiteSpace(booking.bkg_etd))
//             {
//                 throw new Exception("ETD can not null");
//             }
//             if (string.IsNullOrWhiteSpace(booking.bkg_eta))
//             {
//                 throw new Exception("ETA can not null");
//             }
//             if (string.IsNullOrWhiteSpace(booking.bkg_preferred_carrier))
//             {
//                 throw new Exception("Carrier can not null");
//             }
//             if (string.IsNullOrWhiteSpace(booking.bkg_carrier_contract_number))
//             {
//                 throw new Exception("Contract No can not null");
//             }
//             if (string.IsNullOrWhiteSpace(booking.bkg_release_type))
//             {
//                 throw new Exception("Release Type can not null");
//             }
//             if (booking.bkg_is_forward_registered == 1)
//             {
//                 throw new AppException($"Booking {booking.bkg_consign_no} is locked.");
//             }
//             var ii = _repositoryService.ShpShipmentRepository.GetAllReadonly()
//                  .Where(a => a.shp_consign_no == booking.bkg_consign_no)
//                  .Count();
//             if (ii > 0)
//             {
//                 throw new AppException($"Shipment number {booking.bkg_consign_no} already exists.");
//             }

//             var shipmentEntity = ObjectMapper.Map<SHP_SHIPMENT>(new ShpShipmentCreateUpdateDtoInput
//             {
//                 pk = Guid.NewGuid().ToString(),
//                 shp_consign_no = booking.bkg_consign_no, // shipment number 与 booking 保持一致
//                 shp_house_bill = booking.bkg_consign_no, // 创建时保持一致，后面手动可以修改
//                 shp_transport_mode = booking.bkg_transport_mode,
//                 shp_origin = booking.bkg_origin,
//                 shp_origin_name = booking.bkg_origin_name,
//                 shp_destination = booking.bkg_destination,
//                 shp_destination_name = booking.bkg_destination_name,
//                 shp_etd = booking.bkg_etd,
//                 shp_cargo_ready = booking.bkg_cargo_ready,
//                 shp_actual_weight = booking.bkg_actual_weight,
//                 shp_actual_volume = booking.bkg_actual_volume,
//                 shp_actual_chargeable = booking.bkg_actual_chargeable,
//                 shp_total_package_count = booking.bkg_total_package_count,
//                 shp_inco = booking.bkg_inco,
//                 shp_freight_terms = booking.bkg_freight_terms,
//                 shp_release_type = booking.bkg_release_type,
//                 shp_packing_mode = booking.bkg_packing_mode,
//                 shp_additional_terms = booking.bkg_additional_terms,
//                 shp_a_rcv = booking.bkg_a_rcv,
//                 shp_service_level = booking.bkg_service_level,
//                 shp_booking_allocation_line = booking.bkg_booking_allocation_line,
//                 shp_booking_party = booking.bkg_booking_party,
//                 shp_booking_reference = booking.bkg_booking_reference,
//                 shp_cargo_receipt = booking.bkg_cargo_receipt,
//                 shp_carrier_contract_number = booking.bkg_carrier_contract_number,
//                 shp_client_requested_eta = booking.bkg_client_requested_eta,
//                 shp_coload_master_shipment = booking.bkg_coload_master_shipment,
//                 shp_commodity = booking.bkg_commodity,
//                 shp_company_tariff_level = booking.bkg_company_tariff_level,
//                 shp_consol_reference = booking.bkg_consol_reference,
//                 shp_container_load_plan = booking.bkg_container_load_plan,
//                 shp_delivery_agent_name = booking.bkg_delivery_agent_name,
//                 shp_delivery_due_date = booking.bkg_delivery_due_date,
//                 shp_discharge_port = booking.bkg_discharge_port,
//                 shp_discharge_port_name = booking.bkg_discharge_port_name,
//                 shp_eta = booking.bkg_eta,
//                 shp_export_depot_address = booking.bkg_export_depot_address,
//                 shp_est_delivery = booking.bkg_est_delivery,
//                 shp_est_pickup = booking.bkg_est_pickup,
//                 shp_gateway_service_level = booking.bkg_gateway_service_level,
//                 shp_goods_description = booking.bkg_goods_description,
//                 shp_goods_value = booking.bkg_goods_value,
//                 shp_goods_value_currency = booking.bkg_goods_value_currency,
//                 shp_delivery_mode = booking.bkg_delivery_mode,
//                 shp_import_depot_address = booking.bkg_import_depot_address,
//                 shp_insurance_currency = booking.bkg_insurance_currency,
//                 shp_insurance_value = booking.bkg_insurance_value,
//                 shp_is_cancelled = booking.bkg_is_cancelled,
//                 shp_is_forward_registered = 1,
//                 shp_is_direct_booking = 0,
//                 shp_is_split_shipment = 1,
//                 shp_load_port = booking.bkg_load_port,
//                 shp_load_port_name = booking.bkg_load_port_name,
//                 shp_marks_nos = booking.bkg_marks_nos,
//                 shp_one_time_quote = booking.bkg_one_time_quote,
//                 shp_outer_packs = booking.bkg_outer_packs,
//                 shp_packing_order = booking.bkg_packing_order,
//                 shp_pack_type = booking.bkg_pack_type,
//                 shp_phase = "ALL",
//                 shp_place_of_delivery = booking.bkg_place_of_delivery,
//                 shp_place_of_delivery_name = booking.bkg_place_of_delivery_name,
//                 shp_place_of_receipt = booking.bkg_place_of_receipt,
//                 shp_place_of_receipt_name = booking.bkg_place_of_receipt_name,
//                 shp_preferred_carrier = booking.bkg_preferred_carrier,
//                 shp_shipment_status = "CNF",
//                 shp_shipment_type = booking.bkg_shipment_type,
//                 shp_shipped_on_board = booking.bkg_shipped_on_board,
//                 shp_shipped_on_board_date = booking.bkg_shipped_on_board_date,
//                 shp_split_switch_shipment = booking.bkg_split_switch_shipment,
//                 shp_supplier_booking = booking.bkg_supplier_booking,
//                 shp_tranship_agent_name = booking.bkg_tranship_agent_name,
//                 shp_transit_time = booking.bkg_transit_time,
//                 shp_transit_time_unit = booking.bkg_transit_time_unit,
//                 shp_unit_of_volume = booking.bkg_unit_of_volume,
//                 shp_unit_of_weight = booking.bkg_unit_of_weight,
//                 shp_volume_factor = booking.bkg_volume_factor,
//                 shp_volume_weight = booking.bkg_volume_weight,
//                 shp_warehouse_location = booking.bkg_warehouse_location,
//                 shp_job_rep_cs = booking.bkg_job_rep_cs,
//                 shp_job_rep_cs_name = booking.bkg_job_rep_cs_name,
//                 shp_job_rep_ops = booking.bkg_job_rep_ops,
//                 shp_job_rep_ops_name = booking.bkg_job_rep_ops_name,
//                 shp_job_rep_sales = booking.bkg_job_rep_sales,
//                 shp_job_rep_sales_name = booking.bkg_job_rep_sales_name,
//                 shp_doc_cut_off_date = booking.bkg_doc_cut_off_date,
//                 shp_port_cargo_cut_off_date = booking.bkg_port_cargo_cut_off_date,
//                 shp_so_confirm_date = booking.bkg_so_confirm_date,
//                 shp_vgm_cut_off_date = booking.bkg_vgm_cut_off_date,
//                 shp_po_number = booking.bkg_po_number,
//                 shp_so_number = booking.bkg_so_number,
//                 shp_actual_chargeable_unit = booking.bkg_actual_chargeable_unit,
//                 shp_volume_weight_unit = booking.bkg_volume_weight_unit,
//                 shp_pack_type_desc = booking.bkg_pack_type_desc,
//                 shp_preferred_carrier_name = booking.bkg_preferred_carrier_name,
//                 shp_dagent_fee = booking.bkg_dagent_fee,
//                 shp_empty_pickup = null,
//                 shp_gate_in = null,
//                 shp_vgm_weight = null,
//                 shp_vgm_weight_unit = null,
//                 shp_bill_of_lading_pdf_url = null

//             });
//             shipmentEntity.Id = await _repositoryService.ShpShipmentRepository.InsertAndGetIdAsync(shipmentEntity);

//             var jobEntity = _repositoryService.JobJobRepository.GetAllReadonly()
//                .FirstOrDefault(a => a.job_parent_id == booking.pk
//                    && a.job_parent_table_code == "BKG");
//             if (jobEntity != null)
//             {
//                 var newJobEntity = ObjectMapper.Map<JOB_JOB>(jobEntity);
//                 newJobEntity.Id = 0;
//                 newJobEntity.pk = Guid.NewGuid().ToString();
//                 newJobEntity.job_is_active = 1;
//                 newJobEntity.job_parent_id = shipmentEntity.pk;
//                 newJobEntity.job_parent_table_code = "SHP";
//                 newJobEntity.job_job_num = shipmentEntity.shp_consign_no; // 与 shipment保持一致 
//                 newJobEntity.job_status = "WRK";
//                 await _repositoryService.JobJobRepository.InsertAsync(newJobEntity);
//             }

//             var addrs = _repositoryService.AddJobAddressRepository.GetAllReadonly()
//                 .Where(a => a.add_parent_id == booking.pk
//                     && a.add_parent_table_code == "BKG")
//                 .ToList();
//             foreach (var addr in addrs)
//             {
//                 var newAddrEntity = ObjectMapper.Map<ADD_JOB_ADDRESS>(addr);
//                 newAddrEntity.Id = 0;
//                 newAddrEntity.pk = Guid.NewGuid().ToString();
//                 newAddrEntity.add_is_active = 1;
//                 newAddrEntity.add_parent_id = shipmentEntity.pk;
//                 newAddrEntity.add_parent_table_code = "SHP";
//                 await _repositoryService.AddJobAddressRepository.InsertAsync(newAddrEntity);
//             }

//             var containers = _repositoryService.CtrContainerRepository.GetAllReadonly()
//                 .Where(a => a.ctr_booking == booking.pk)
//                 .ToList();
//             foreach (var ctr in containers)
//             {
//                 var newCtrEntity = ObjectMapper.Map<CTR_CONTAINER>(ctr);
//                 newCtrEntity.Id = 0;
//                 newCtrEntity.pk = Guid.NewGuid().ToString();
//                 newCtrEntity.ctr_is_active = 1;
//                 newCtrEntity.ctr_shipment = shipmentEntity.pk;
//                 newCtrEntity.ctr_booking = null;
//                 await _repositoryService.CtrContainerRepository.InsertAsync(newCtrEntity);
//             }
//             var packings = _repositoryService.PacJobPackingRepository.GetAllReadonly()
//                 .Where(a => a.pac_bkg == booking.pk)
//                 .ToList();
//             foreach (var pac in packings)
//             {
//                 var newPacEntity = ObjectMapper.Map<PAC_JOB_PACKING>(pac);
//                 newPacEntity.Id = 0;
//                 newPacEntity.pk = Guid.NewGuid().ToString();
//                 newPacEntity.pac_shp = shipmentEntity.pk;
//                 newPacEntity.pac_is_active = 1;
//                 newPacEntity.pac_bkg = null;
//                 await _repositoryService.PacJobPackingRepository.InsertAsync(newPacEntity);
//             }

//             if (input.is_create_consol == "Y")
//             {
//                 #region 自动创建 CON 并绑定 SHP
//                 {
//                     await _conConsolApplication.Create(new ConConsolCreateInput
//                     {
//                         con_transport_mode = shipmentEntity.shp_transport_mode,
//                         con_consol_mode = shipmentEntity.shp_packing_mode,
//                         con_awb_service_level = shipmentEntity.shp_service_level,
//                         con_booking_reference = shipmentEntity.shp_booking_reference,
//                         con_shipped_on_board_date = shipmentEntity.shp_shipped_on_board_date,
//                         con_prepaid_collect = shipmentEntity.shp_freight_terms,
//                         con_load_port = shipmentEntity.shp_load_port,
//                         con_discharge_port = shipmentEntity.shp_discharge_port,
//                         con_release_type = shipmentEntity.shp_release_type,
//                         con_carrier_contract_number = shipmentEntity.shp_carrier_contract_number,
//                         con_allocation_line = shipmentEntity.shp_booking_allocation_line,
//                         con_consol_commodity = shipmentEntity.shp_commodity,
//                         con_etd = shipmentEntity.shp_etd,
//                         con_eta = shipmentEntity.shp_eta,
//                         con_origin = shipmentEntity.shp_origin,
//                         con_destination = shipmentEntity.shp_destination,
//                         shipment_pks = new List<string> { shipmentEntity.pk }
//                     });
//                 }
//                 #endregion
//             }
//             booking.bkg_is_forward_registered = 1; // convert to shipment
//             await _repositoryService.BkgBookingRepository.UpdateAsync(booking);

//             output.pk = shipmentEntity.pk;
//             output.Id = shipmentEntity.Id;
//             output.shp_consign_no = shipmentEntity.shp_consign_no;
//             return output;
//         }

//         public async Task<byte[]> Export(BookingTblInput input)
//         {
//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;
//             whereIf += TblBuildWhere(input.filters, dp);

//             var sql = @$"
// SELECT t.*
// FROM bkg_booking t
// where 1 = 1
//     AND t.bkg_is_cancelled = 0
//     AND t.bkg_is_forward_registered = 0
//     {whereIf}
// ";

//             var orderBy = @"ORDER BY t.id desc";

//             var pageSql = @$"
// {sql}
// {orderBy}
// OFFSET {input.SkipCount} ROWS FETCH NEXT {input.MaxResultCount} ROWS ONLY
// ";

//             var list = await _appSqlServerRepository.QueryAsync<BookingTblOutputDto>(pageSql, dp);

//             var addrs = new List<AddJobAddressDtoOutput>();
//             var pk_list = list.Select(a => a.pk).Distinct().ToArray();

//             var packings = new List<PacJobPackingDtoOutput>();

//             if (pk_list.Length > 0)
//             {
//                 using (var multi = await _appSqlServerRepository.QueryMultipleAsync($@"
// SELECT t.*
// FROM add_job_address t
// where 1 = 1
//     AND t.add_is_active = 1
//     AND t.add_parent_table_code ='BKG'
//     AND t.add_parent_id in @pks;

// SELECT t.*
// FROM pac_job_packing t
// where 1 = 1
//     AND t.pac_is_active = 1
//     AND t.pac_bkg IN @pks           
// ", new { pks = pk_list }))
//                 {
//                     var _list1 = await multi.ReadAsync<AddJobAddressDtoOutput>();
//                     var _list2 = await multi.ReadAsync<PacJobPackingDtoOutput>();

//                     addrs = _list1.AsList();
//                     packings = _list2.AsList();
//                 }
//             }
//             foreach (var ll in list)
//             {
//                 if (addrs.Any(a => a.add_address_type == "SHIPPER"))
//                 {
//                     ll.shipper = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "BKG"
//                         && a.add_address_type == "SHIPPER");
//                 }
//                 if (addrs.Any(a => a.add_address_type == "CONSIGNEE"))
//                 {
//                     ll.consignee = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "BKG"
//                         && a.add_address_type == "CONSIGNEE");
//                 }
//                 if (addrs.Any(a => a.add_address_type == "NOTIFY_PARTY"))
//                 {
//                     ll.notify_party = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "BKG"
//                         && a.add_address_type == "NOTIFY_PARTY");
//                 }

//                 ll.pac_list = packings.Where(a => a.pac_bkg == ll.pk).ToList();

//             }

//             using (var package = new OfficeOpenXml.ExcelPackage())
//             {
//                 var worksheet = package.Workbook.Worksheets.Add("Bookings");

//                 // Add header row
//                 worksheet.Cells[1, 1].Value = "Booking No";
//                 worksheet.Cells[1, 2].Value = "Shipper";
//                 worksheet.Cells[1, 3].Value = "Consignee";
//                 worksheet.Cells[1, 4].Value = "Origin";
//                 worksheet.Cells[1, 5].Value = "Destination";
//                 worksheet.Cells[1, 6].Value = "ETD";
//                 worksheet.Cells[1, 7].Value = "ETA";
//                 worksheet.Cells[1, 8].Value = "Transport Mode";
//                 worksheet.Cells[1, 9].Value = "Packing Mode";
//                 worksheet.Cells[1, 10].Value = "Gross Weight";
//                 worksheet.Cells[1, 11].Value = "Volume";
//                 worksheet.Cells[1, 12].Value = "Chargeable Weight";
//                 worksheet.Cells[1, 13].Value = "No. of Packages";
//                 worksheet.Cells[1, 14].Value = "Inco Term";
//                 worksheet.Cells[1, 15].Value = "Freight Terms";

//                 // Add data rows
//                 for (int i = 0; i < list.Count(); i++)
//                 {
//                     var item = list.ElementAt(i);
//                     worksheet.Cells[i + 2, 1].Value = item.bkg_consign_no;
//                     worksheet.Cells[i + 2, 2].Value = item.shipper?.add_address_name;
//                     worksheet.Cells[i + 2, 3].Value = item.consignee?.add_address_name;
//                     worksheet.Cells[i + 2, 4].Value = item.bkg_origin;
//                     worksheet.Cells[i + 2, 5].Value = item.bkg_destination;
//                     worksheet.Cells[i + 2, 6].Value = item.bkg_etd;
//                     worksheet.Cells[i + 2, 7].Value = item.bkg_eta;
//                     worksheet.Cells[i + 2, 8].Value = item.bkg_transport_mode;
//                     worksheet.Cells[i + 2, 9].Value = item.bkg_packing_mode;
//                     worksheet.Cells[i + 2, 10].Value = item.bkg_actual_weight;
//                     worksheet.Cells[i + 2, 11].Value = item.bkg_actual_volume;
//                     worksheet.Cells[i + 2, 12].Value = item.bkg_actual_chargeable;
//                     worksheet.Cells[i + 2, 13].Value = item.bkg_total_package_count;
//                     worksheet.Cells[i + 2, 14].Value = item.bkg_inco;
//                     worksheet.Cells[i + 2, 15].Value = item.bkg_freight_terms;
//                 }

//                 // Auto fit columns
//                 worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

//                 return package.GetAsByteArray();
//             }
//         }

//         public async Task<BookingOcrNewBookingOutput> OcrNewBooking(string fileName, byte[] fileBytes)
//         {
//             var output = new BookingOcrNewBookingOutput();
//             if (string.IsNullOrWhiteSpace(_facadeConfiguration.OCRUrl))
//             {
//                 Logger.Warn("OCR API Not Configure.");
//                 throw new AppException("OCR Fail.");
//             }
//             var res = await _thirdPartyOCRApiClient.OCRAsync(_facadeConfiguration.OCRUrl, fileBytes, fileName);
//             if (string.IsNullOrWhiteSpace(res))
//             {
//                 throw new AppException("OCR Fail.");
//             }
//             var dd = res.FromJsonString<BookingOcrNewBookingResponse>();
//             if (dd == null)
//             {
//                 throw new AppException("OCR Fail.");
//             }
//             if (dd.BookingSea == null)
//             {
//                 throw new AppException("OCR Fail.");
//             }
//             if (dd.BookingSea.Shipper != null)
//             {
//                 output.shipper = new AddJobAddressDtoOutput
//                 {
//                     add_address_name = dd.BookingSea.Shipper.Name,
//                     add_address1 = dd.BookingSea.Shipper.Address1,
//                     add_address2 = dd.BookingSea.Shipper.Address2,
//                     add_address3 = dd.BookingSea.Shipper.Address3,
//                     add_city = dd.BookingSea.Shipper.City,
//                     add_country_code = dd.BookingSea.Shipper.CountryCode,
//                     add_email = dd.BookingSea.Shipper.Email,
//                     add_fax = dd.BookingSea.Shipper.Fax,
//                     add_phone = dd.BookingSea.Shipper.Phone,
//                     add_postal_code = dd.BookingSea.Shipper.PostalCode,
//                     add_state = dd.BookingSea.Shipper.State,
//                     add_address_type = "SHIPPER"
//                 };
//             }
//             if (dd.BookingSea.Consignee != null)
//             {
//                 output.consignee = new AddJobAddressDtoOutput
//                 {
//                     add_address_name = dd.BookingSea.Consignee.Name,
//                     add_address1 = dd.BookingSea.Consignee.Address1,
//                     add_address2 = dd.BookingSea.Consignee.Address2,
//                     add_address3 = dd.BookingSea.Consignee.Address3,
//                     add_city = dd.BookingSea.Consignee.City,
//                     add_country_code = dd.BookingSea.Consignee.CountryCode,
//                     add_email = dd.BookingSea.Consignee.Email,
//                     add_fax = dd.BookingSea.Consignee.Fax,
//                     add_phone = dd.BookingSea.Consignee.Phone,
//                     add_postal_code = dd.BookingSea.Consignee.PostalCode,
//                     add_state = dd.BookingSea.Consignee.State,
//                     add_address_type = "CONSIGNEE"
//                 };
//             }
//             if (dd.BookingSea.NotifyParty != null)
//             {
//                 output.notify_party = new AddJobAddressDtoOutput
//                 {
//                     add_address_name = dd.BookingSea.NotifyParty.Name,
//                     add_address1 = dd.BookingSea.NotifyParty.Address1,
//                     add_address2 = dd.BookingSea.NotifyParty.Address2,
//                     add_address3 = dd.BookingSea.NotifyParty.Address3,
//                     add_city = dd.BookingSea.NotifyParty.City,
//                     add_country_code = dd.BookingSea.NotifyParty.CountryCode,
//                     add_email = dd.BookingSea.NotifyParty.Email,
//                     add_fax = dd.BookingSea.NotifyParty.Fax,
//                     add_phone = dd.BookingSea.NotifyParty.Phone,
//                     add_postal_code = dd.BookingSea.NotifyParty.PostalCode,
//                     add_state = dd.BookingSea.NotifyParty.State,
//                     add_address_type = "NOTIFY_PARTY"
//                 };
//             }
//             if (int.TryParse(dd.BookingSea.NoOfPkgs, out var _noOfPkgs))
//             {
//                 output.bkg_total_package_count = _noOfPkgs;
//             }
//             output.bkg_transport_mode = "SEA";
//             if (!string.IsNullOrWhiteSpace(dd.BookingSea.FreightTerms))
//             {
//                 if (dd.BookingSea.FreightTerms.Equals("prepaid", StringComparison.OrdinalIgnoreCase))
//                 {
//                     output.bkg_freight_terms = "PP";
//                 }
//                 else
//                 {
//                     output.bkg_freight_terms = "CC";
//                 }
//             }
//             output.bkg_goods_description = dd.BookingSea.DescriptionOfGoods;
//             if (dd.BookingSea.PlaceOfReceipt != null)
//             {
//                 output.bkg_place_of_receipt = dd.BookingSea.PlaceOfReceipt.UnlocCode;
//                 output.bkg_place_of_receipt_name = dd.BookingSea.PlaceOfReceipt.Name;
//                 output.bkg_origin = dd.BookingSea.PlaceOfReceipt.UnlocCode;
//                 output.bkg_origin_name = dd.BookingSea.PlaceOfReceipt.Name;
//             }
//             if (dd.BookingSea.PortOfLoading != null)
//             {
//                 output.bkg_load_port = dd.BookingSea.PortOfLoading.UnlocCode;
//                 output.bkg_load_port_name = dd.BookingSea.PortOfLoading.Name;
//                 if (string.IsNullOrWhiteSpace(output.bkg_origin))
//                 {
//                     output.bkg_origin = dd.BookingSea.PortOfLoading.UnlocCode;
//                     output.bkg_origin_name = dd.BookingSea.PortOfLoading.Name;
//                 }
//             }
//             if (dd.BookingSea.PortOfDischarge != null)
//             {
//                 output.bkg_discharge_port = dd.BookingSea.PortOfDischarge.UnlocCode;
//                 output.bkg_discharge_port_name = dd.BookingSea.PortOfDischarge.Name;
//                 output.bkg_destination = dd.BookingSea.PortOfDischarge.UnlocCode;
//                 output.bkg_destination_name = dd.BookingSea.PortOfDischarge.Name;
//             }
//             if (dd.BookingSea.PortOfDelivery != null)
//             {
//                 output.bkg_place_of_delivery = dd.BookingSea.PortOfDelivery.UnlocCode;
//                 output.bkg_place_of_delivery_name = dd.BookingSea.PortOfDelivery.Name;
//                 if (string.IsNullOrWhiteSpace(output.bkg_destination))
//                 {
//                     output.bkg_destination = dd.BookingSea.PortOfDelivery.UnlocCode;
//                     output.bkg_destination_name = dd.BookingSea.PortOfDelivery.Name;
//                 }
//             }
//             if (decimal.TryParse(dd.BookingSea.Cbm, out var _cbm))
//             {
//                 output.bkg_actual_volume = _cbm;
//             }
//             output.bkg_unit_of_volume = "M3";
//             if (decimal.TryParse(dd.BookingSea.GrossWeight, out var _gw))
//             {
//                 output.bkg_actual_weight = _gw;
//             }
//             output.bkg_unit_of_weight = dd.BookingSea.GrossWeightUnit;

//             if (dd.BookingSea.CargoDetails != null && dd.BookingSea.CargoDetails.Any())
//             {
//                 output.bkg_packing_mode = "LCL";
//                 var i = 0;
//                 foreach (var c in dd.BookingSea.CargoDetails)
//                 {
//                     i++;
//                     output.pac_list.Add(new PacJobPackingDtoOutput
//                     {
//                         Id = i,
//                         pk = null,
//                         pac_description = c.Description,
//                         pac_gross_weight = decimal.TryParse(c.GrossWeight, out var c_gw) ? c_gw : null,
//                         pac_weight_unit = c.GrossWeightUnit,
//                         pac_marks_and_numbers = c.MarksAndNumbers,
//                         pac_actual_volume = decimal.TryParse(c.MeasurementCbm, out var c_cbm) ? c_cbm : null,
//                         pac_uom = "M3",
//                         pac_pack_type = !string.IsNullOrWhiteSpace(c.PackageType) ? c.PackageType.Replace("(s)", "").ToUpper() : null,
//                         pac_package_count = int.TryParse(c.Quantity, out var _cc) ? _cc : null,
//                     });
//                 }
//             }

//             return output;
//         }
//     }
// }
