// using Abp.BackgroundJobs;
// using Abp.Extensions;
// using Abp.Json;
// using Abp.Runtime.Caching;
// using Abp.Timing;
// using Dapper;
// using Facade;
// using Microsoft.EntityFrameworkCore;
// using OfficeOpenXml;
// using SjcEBooking.Application.Consol;
// using SjcEBooking.Application.Consol.Dto;
// using SjcEBooking.Application.Organization;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Shipment.Cache;
// using SjcEBooking.Application.Shipment.Dto;
// using SjcEBooking.Application.Shipment.Job;
// using SjcEBooking.DomainService.Authorization.Session;
// using SjcEBooking.DomainService.Repositories;
// using SjcEBooking.DomainService.Sequence;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Linq;
// using System.Linq.Dynamic.Core;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Shipment
// {
//     public class ShipmentApplication : SjcEBookingApplicationBase, IShipmentApplication
//     {
//         private readonly IAppSqlServerRepository _appSqlServerRepository;
//         private readonly IRepositoryService _repositoryService;
//         private readonly ICacheManager _cacheManager;
//         private readonly ISessionManager _sessionManager;
//         private readonly IBackgroundJobManager _backgroundJobManager;
//         private readonly IConConsolApplication _conConsolApplication;
//         private readonly IOrganizationApplication _organizationApplication;
//         private readonly ISequenceService _sequenceService;
//         public ShipmentApplication(
//             IAppSqlServerRepository appSqlServerRepository,
//             IRepositoryService repositoryService,
//             ICacheManager cacheManager,
//             ISessionManager sessionManager,
//             IBackgroundJobManager backgroundJobManager,
//             IConConsolApplication conConsolApplication,
//             ISequenceService sequenceService,
//             IOrganizationApplication organizationApplication
//             )
//         {
//             _appSqlServerRepository = appSqlServerRepository;
//             _repositoryService = repositoryService;
//             _cacheManager = cacheManager;
//             _sessionManager = sessionManager;
//             _backgroundJobManager = backgroundJobManager;
//             _conConsolApplication = conConsolApplication;
//             _sequenceService = sequenceService;
//             _organizationApplication = organizationApplication;
//         }

//         private static string TblBuildWhere(List<ShipmentTblInputDto> filters, Dapper.DynamicParameters dp)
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
//                         if (item.key == "shp_etd")
//                         {
//                             parts.Add($" AND CAST(t.shp_etd AS DATETIME2) >= CAST({paramNameStart} AS DATETIME2) ");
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
//                         if (item.key == "shp_etd")
//                         {
//                             parts.Add($" AND CAST(t.shp_etd AS DATETIME2) < DATEADD(DAY, 1, CAST({paramNameEnd} AS DATETIME2)) ");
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

//         public async Task<ShipmentTblOutput> Tbl(ShipmentTblInput input)
//         {
//             var output = new ShipmentTblOutput();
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
//       AND t1.job_parent_table_code = 'SHP'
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
// SELECT t.*
// FROM shp_shipment t
// where 1 = 1
//     AND t.shp_is_cancelled = 0
//     AND t.shp_is_forward_registered = 1
//     {whereIf}
// ";
//             var orderBy = @"ORDER BY t.id desc";

//             var totalSql = @$"
// SELECT COUNT(*)
// FROM shp_shipment t
// where 1 = 1
//     AND t.shp_is_cancelled = 0
//     AND t.shp_is_forward_registered = 1
//     {whereIf}
// ";
//             var pageSql = @$"
// {sql}
// {orderBy}
// OFFSET @skipCount ROWS FETCH NEXT @takeCount ROWS ONLY
// ";
//             dp.Add("skipCount", input.SkipCount);
//             dp.Add("takeCount", input.MaxResultCount);
//             // 分页查询
//             var total = 0;
//             var list = new List<ShipmentTblOutputDto>();
//             using (var multi = await _appSqlServerRepository.QueryMultipleAsync($@"
// {totalSql};
// {pageSql}             
// ", dp))
//             {
//                 var _total = await multi.ReadFirstAsync<int>();
//                 var _list = await multi.ReadAsync<ShipmentTblOutputDto>();

//                 total = _total;
//                 list = _list.AsList();
//             }

//             var pk_list = list.Select(a => a.pk).Distinct().ToArray();
//             var addrs = new List<AddJobAddressDtoOutput>();
//             var packings = new List<PacJobPackingDtoOutput>();
//             var poLines = new List<JobPoDtoOutput>();
//             var notes = new List<JobNotesDtoOutput>();
//             var docDatas = new List<JobDocDataDtoOutput>();
//             var consol_list = new List<ShipmentTblConConsolDto>();
//             var consol_addrs = new List<AddJobAddressDtoOutput>();
//             var consol_containers = new List<CtrContainerDtoOutput>();
//             var routing_list = new List<RoutingDtoOutput>();
//             var job_list = new List<JobJobDtoOutput>();

//             if (pk_list.Length > 0)
//             {
//                 var mmSql = @"
// SELECT t.*
// FROM add_job_address t
// where 1 = 1
//     AND t.add_is_active = 1
//     AND t.add_parent_table_code ='SHP'
//     AND t.add_parent_id in @pks;

// SELECT t.*
// FROM pac_job_packing t
// where 1 = 1
//     AND t.pac_is_active = 1
//     AND t.pac_shp IN  @pks;

// SELECT t.*
// FROM job_po t
// where 1 = 1
//     AND t.shipment_pk in @pks;

// SELECT t.*
// FROM job_notes t
// where 1 = 1
//     AND t.parent_table ='SHP'
//     AND t.related_key in @pks;

// SELECT t.*
// FROM job_doc_data t
// where 1 = 1
//     AND t.parent_table ='SHP'
//     AND t.related_key in @pks
// ORDER BY
//     t.related_key,
//     CASE WHEN t.bill_type = 'SBL' THEN 1 ELSE 0 END,
//     t.CreationTime DESC,
//     t.Id DESC;

// SELECT c.*,
//        s.csl_shipment shipment_pk
// FROM con_consol c
//     INNER JOIN csl_con_ship s on s.csl_consol = c.pk
// WHERE 1=1
//     AND c.con_is_cancelled = 0
//     AND s.csl_shipment IN @pks;

// SELECT
//   t.*
// FROM
//   add_job_address t
// WHERE
//   1 = 1
//   AND t.add_is_active = 1
//   AND t.add_parent_table_code = 'CON'
//   AND EXISTS (
//     SELECT
//       1
//     FROM
//       con_consol c
//       INNER JOIN csl_con_ship s ON s.csl_consol = c.pk
//     WHERE
//       1 = 1
//       AND c.con_is_cancelled = 0
//       AND t.add_parent_id = c.pk
//       AND s.csl_shipment IN @pks
//   );

// SELECT
//   r.*
// FROM
//   ROUTING r
// WHERE
//   1 = 1
//   AND r.routing_is_active = 1
//   AND r.routing_parent_type = 'CON'
//   AND EXISTS (
//     SELECT
//       1
//     FROM
//       CON_CONSOL c
//       INNER JOIN CSL_CON_SHIP s ON s.csl_consol = c.pk
//     WHERE
//       1 = 1
//       AND c.con_is_cancelled = 0
//       AND r.routing_parent_pk = c.pk
//       AND s.csl_shipment IN @pks
//   );

// SELECT
//   r.*
// FROM
//   ctr_container r
// WHERE
//   1 = 1
//   AND r.ctr_is_active = 1
//   AND EXISTS (
//     SELECT
//       1
//     FROM
//       CON_CONSOL c
//       INNER JOIN CSL_CON_SHIP s ON s.csl_consol = c.pk
//     WHERE
//       1 = 1
//       AND r.ctr_consol = c.pk
//       AND c.con_is_cancelled = 0
//       AND s.csl_shipment IN @pks
//   );
// ";
//                 var dp2 = new Dapper.DynamicParameters();
//                 dp2.Add("pks", pk_list);
//                 if (!string.IsNullOrWhiteSpace(userBranchPk))
//                 {
//                     mmSql += @"
// SELECT t.*
// FROM job_job t
// where 1 = 1
// AND t.job_is_active = 1
//     AND t.job_parent_table_code ='SHP'
//     AND t.job_branch = @job_branch
//     AND t.job_parent_id in @pks;
// ";
//                     dp2.Add("job_branch", userBranchPk);
//                 }
//                 using (var ggg = await _appSqlServerRepository.QueryMultipleAsync(mmSql, dp2))
//                 {
//                     addrs = ggg.Read<AddJobAddressDtoOutput>().AsList();
//                     packings = ggg.Read<PacJobPackingDtoOutput>().AsList();
//                     poLines = ggg.Read<JobPoDtoOutput>().AsList();
//                     notes = ggg.Read<JobNotesDtoOutput>().AsList();
//                     docDatas = ggg.Read<JobDocDataDtoOutput>().AsList();
//                     var _consol = await ggg.ReadAsync<ShipmentTblConConsolDto>();
//                     consol_list = _consol.AsList();
//                     var _consol_addrs = await ggg.ReadAsync<AddJobAddressDtoOutput>();
//                     consol_addrs = _consol_addrs.AsList();
//                     var _routing = await ggg.ReadAsync<RoutingDtoOutput>();
//                     routing_list = _routing.AsList();
//                     var _consol_containers = await ggg.ReadAsync<CtrContainerDtoOutput>();
//                     consol_containers = _consol_containers.AsList();

//                     if (!string.IsNullOrWhiteSpace(userBranchPk))
//                     {
//                         var _job = await ggg.ReadAsync<JobJobDtoOutput>();
//                         job_list = _job.AsList();
//                     }
//                 }
//             }
//             foreach (var ll in list)
//             {
//                 if (addrs.Any(a => a.add_address_type == "SHIPPER"))
//                 {
//                     ll.shipper = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "SHP"
//                         && a.add_address_type == "SHIPPER");
//                     ll.shipper_name = ll.shipper?.add_address_name;
//                 }
//                 if (addrs.Any(a => a.add_address_type == "CONSIGNEE"))
//                 {
//                     ll.consignee = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "SHP"
//                         && a.add_address_type == "CONSIGNEE");
//                     ll.consignee_name = ll.consignee?.add_address_name;
//                 }
//                 if (addrs.Any(a => a.add_address_type == "NOTIFY_PARTY"))
//                 {
//                     ll.notify_party = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "SHP"
//                         && a.add_address_type == "NOTIFY_PARTY");
//                 }
//                 if (addrs.Any(a => a.add_address_type == "NOTIFY_PARTY2"))
//                 {
//                     ll.notify_party2 = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "SHP"
//                         && a.add_address_type == "NOTIFY_PARTY2");
//                 }
//                 if (addrs.Any(a => a.add_address_type == "PICKUP"))
//                 {
//                     ll.pickup = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "SHP"
//                         && a.add_address_type == "PICKUP");
//                 }
//                 if (addrs.Any(a => a.add_address_type == "DELIVERY"))
//                 {
//                     ll.delivery = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "SHP"
//                         && a.add_address_type == "DELIVERY");
//                 }

//                 ll.pac_list = packings.Where(a => a.pac_shp == ll.pk).ToList();

//                 ll.po_lines_list = poLines.Where(a => a.shipment_pk == ll.pk).ToList();
//                 ll.notes_list = notes.Where(a => a.parent_table == "SHP"
//                     && a.related_key == ll.pk).ToList();

//                 ll.doc_data_list = docDatas.Where(a => a.parent_table == "SHP"
//                     && a.related_key == ll.pk).ToList();
//
//                 var doc_data = ll.doc_data_list.FirstOrDefault(a => a.bill_type != "SBL");
//                 if (doc_data != null)
//                 {
//                     ll.doc_data = doc_data;
//                 }

//                 var consol = consol_list.FirstOrDefault(a => a.con_is_cancelled == 0
//                     && a.shipment_pk == ll.pk);
//                 if (consol != null)
//                 {
//                     ll.consol = consol;
//                     var dd = consol_addrs.FirstOrDefault(a => a.add_parent_id == consol.pk
//                            && a.add_parent_table_code == "CON"
//                            && a.add_address_type == "LOCAL_AGENT");
//                     if (dd != null)
//                     {
//                         ll.consol.local_agent = dd;
//                     }

//                     var ds = consol_addrs.FirstOrDefault(a => a.add_parent_id == consol.pk
//                           && a.add_parent_table_code == "CON"
//                           && a.add_address_type == "OVERSEAS_AGENT");
//                     if (ds != null)
//                     {
//                         ll.consol.overseas_agent = ds;
//                     }
//                     ll.consol.routing_list = routing_list.Where(a => a.routing_parent_type == "CON"
//                         && a.routing_parent_pk == ll.consol.pk).Distinct()
//                        .OrderBy(a => a.routing_leg_order).ToList();

//                     ll.consol.container_list = consol_containers.Where(a => a.ctr_consol == ll.consol.pk)
//                         .Distinct()
//                         .ToList();

//                 }

//                 var job = job_list.FirstOrDefault(a => a.job_parent_table_code == "SHP"
//                     && a.job_parent_id == ll.pk);
//                 ll.job = job;
//             }

//             output.Items = list;
//             output.TotalCount = total;
//             return output;
//         }

//         public async Task<ShipmentQueryOrgAddressOutput> QueryOrgAddress(ShipmentQueryOrgAddressInput input)
//         {
//             var output = new ShipmentQueryOrgAddressOutput();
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
//             else if (input.address_type == "AGENT")
//             {
//                 whereIf += " AND t.org_is_consignor = 1 ";
//             }
//             var lookup = new Dictionary<long, ShipmentQueryOrgAddressDto>();
//             await _appSqlServerRepository.QueryAsync<ShipmentQueryOrgAddressDto, OrgContactDtoOutput, ShipmentQueryOrgAddressDto>(@$" 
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

//         public async Task<ShipmentQueryPortCodeOutput> QueryPortCode(ShipmentQueryPortCodeInput input)
//         {
//             var output = new ShipmentQueryPortCodeOutput();
//             input ??= new ShipmentQueryPortCodeInput();
//             if (string.IsNullOrWhiteSpace(input.query))
//             {
//                 return output;
//             }
//             var cache = _cacheManager.GetShipmentQueryPortCodeCache();
//             var cacheKey = input.ToJsonString().ToMd5();
//             var list = await cache.GetAsync(cacheKey, async () =>
//             {
//                 input.query = input.query.Trim().ToUpper();
//                 var whereIf = string.Empty;
//                 var dp = new Dapper.DynamicParameters();
//                 var orderBy = "ORDER BY t.rl_code ASC";
//                 if (!string.IsNullOrWhiteSpace(input.query))
//                 {
//                     whereIf += " AND (t.rl_country_code LIKE @query OR t.rl_port_name LIKE @query OR t.rl_code LIKE @query OR c.[desc] LIKE @query ) ";
//                     orderBy = "ORDER BY (CASE WHEN t.rl_code = LTRIM(RTRIM(@rl_code)) THEN 0 ELSE 1 END) ASC";
//                     dp.Add("query", "%" + input.query + "%");
//                     dp.Add("rl_code", input.query);
//                 }
//                 var list = await _appSqlServerRepository.QueryAsync<RlPortCodeDtoOutput>($@"
// SELECT
// 	top 100 t.id,
//     t.pk,
//     t.rl_code,
//     t.rl_country_code,
//     t.rl_iata,
//     t.rl_is_active,
//     t.rl_port_name + (CASE WHEN c.[desc] IS NOT NULL THEN ', '+ c.[desc] ELSE '' END) AS rl_port_name
// FROM
// 	[dbo].[rl_port_code] t 
//     LEFT JOIN [dbo].[country] c ON c.code = t.rl_country_code AND c.is_active = 1
// WHERE
// 	1 = 1 
//     AND t.rl_is_active = 1
//     AND (t.rl_has_airport = 1 OR t.rl_has_seaport = 1)
// 	{whereIf}
// {orderBy}
// ", dp);
//                 return list.AsList();
//             });
//             if (list.Count == 0)
//             {
//                 cache.Remove(cacheKey);
//             }
//             output.list = list;
//             return output;
//         }

//         public async Task<ShipmentSaveOutput> Save(ShipmentSaveInput input)
//         {
//             input ??= new ShipmentSaveInput();
//             input.shipper ??= new AddJobAddressCreateUpdateDtoInput();
//             input.consignee ??= new AddJobAddressCreateUpdateDtoInput();
//             input.notify_party ??= new AddJobAddressCreateUpdateDtoInput();
//             input.notify_party2 ??= new AddJobAddressCreateUpdateDtoInput();
//             input.pickup ??= new AddJobAddressCreateUpdateDtoInput();
//             input.delivery ??= new AddJobAddressCreateUpdateDtoInput();

//             input.pac_list ??= new List<PacJobPackingCreateUpdateDtoInput>();
//             input.po_lines_list ??= new List<JobPoCreateUpdateDtoInput>();
//             input.notes_list ??= new List<JobNotesCreateUpdateDtoInput>();
//             input.doc_data ??= new JobDocDataCreateUpdateDtoInput();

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
//             if (string.IsNullOrWhiteSpace(input.shp_transport_mode))
//             {
//                 throw new AppException("Transport Mode is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.shp_origin))
//             {
//                 throw new AppException("Origin is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.shp_destination))
//             {
//                 throw new AppException("Destination is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.shp_etd))
//             {
//                 throw new AppException("ETD is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.shp_cargo_ready))
//             {
//                 throw new AppException("Cargo Ready Date is not null.");
//             }
//             if (input.shp_actual_weight.HasValue)
//             {
//                 if (!IsTestDecimal(input.shp_actual_weight.Value.ToString()))
//                 {
//                     throw new AppException("Gross Weight is incorrect.");
//                 }
//             }
//             else
//             {
//                 // 不能为空
//                 throw new AppException("Gross Weight is incorrect.");
//             }

//             if (input.shp_actual_volume.HasValue)
//             {
//                 if (!IsTestDecimal(input.shp_actual_volume.Value.ToString()))
//                 {
//                     throw new AppException("CBM is incorrect.");
//                 }
//             }
//             else
//             {
//                 // 不能为空
//                 throw new AppException("CBM is incorrect.");
//             }
//             if (input.shp_volume_weight.HasValue)
//             {
//                 if (!IsTestDecimal(input.shp_volume_weight.Value.ToString()))
//                 {
//                     throw new AppException("Volume Weight is incorrect.");
//                 }
//             }
//             if (input.shp_actual_chargeable.HasValue)
//             {
//                 if (!IsTestDecimal(input.shp_actual_chargeable.Value.ToString()))
//                 {
//                     throw new AppException("Chargeable Weight is incorrect.");
//                 }
//             }
//             if (input.shp_total_package_count.HasValue)
//             {
//                 if (!IsTestInt(input.shp_total_package_count.Value.ToString()))
//                 {
//                     throw new AppException("No. of Package  is incorrect.");
//                 }
//             }
//             else
//             {
//                 // 不能为空
//                 throw new AppException("No. of Package  is incorrect.");
//             }
//             if (string.IsNullOrWhiteSpace(input.shp_inco))
//             {
//                 throw new AppException("Inco Term is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.shp_freight_terms))
//             {
//                 throw new AppException("Freight Terms is not null.");
//             }
//             if (string.IsNullOrWhiteSpace(input.shp_release_type))
//             {
//                 throw new AppException("Release Type is not null.");
//             }

//             if (input.shp_transport_mode == "SEA" && input.shp_packing_mode == "FCL")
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

//             if (string.IsNullOrWhiteSpace(input.shp_shipped_on_board_date))
//             {
//                 input.shp_shipped_on_board = "N";
//             }
//             else
//             {
//                 input.shp_shipped_on_board = "Y";
//             }
//             var shipmentId = input.Id;
//             string shipmentPk = string.Empty;
//             string shp_consign_no = string.Empty;
//             if (input.Id > 0)
//             {
//                 var entity = await _repositoryService.ShpShipmentRepository.GetAll()
//                     .Where(a => a.Id == input.Id).FirstOrDefaultAsync();
//                 if (entity == null)
//                 {
//                     throw new Exception($"Shipment id {shipmentId} not found.");
//                 }
//                 shipmentPk = entity.pk;
//                 shipmentId = entity.Id;

//                 // 覆盖
//                 ObjectMapper.Map(input, entity);
//                 shp_consign_no = entity.shp_consign_no;
//                 await _repositoryService.ShpShipmentRepository.UpdateAsync(entity);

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
//                 var sequence = await _sequenceService.GenerateAsync("SHP");
//                 shp_consign_no = sequence;
//                 input.shp_consign_no = shp_consign_no; // 自动生成 shipment number
//                 input.pk = Guid.NewGuid().ToString();
//                 shipmentPk = input.pk;
//                 input.shp_phase = "ALL";
//                 input.shp_shipment_status = "CNF";
//                 input.shp_house_bill = shp_consign_no; // 创建时 一样，后面自己修改

//                 var shipmentEntity = ObjectMapper.Map<SHP_SHIPMENT>(input);
//                 shipmentEntity.Id = await _repositoryService.ShpShipmentRepository.InsertAndGetIdAsync(shipmentEntity);
//                 shipmentId = shipmentEntity.Id;

//                 // 只在第一次保存时，判断 进口还是出口
//                 #region  JOB
//                 {
//                     var direction = await _sequenceService.ResolveImportExportType(shipmentEntity.shp_origin);
//                     var jobEntity = ObjectMapper.Map<JOB_JOB>(new JobJobCreateUpdateDtoInput
//                     {
//                         job_is_active = 1,
//                         job_direction = direction,
//                         job_job_num = shipmentEntity.shp_consign_no,
//                         // 如果 Booking 不是從 eBookinig 保存过來的, 那獲取用戶登錄的 公司 / 分公司 / 部門等信息
//                         job_branch = userSession.branch_pk,
//                         job_company = userSession.company_pk,
//                         job_department = userSession.dept_pk,
//                         job_status = "WRK",
//                         job_open_date = "",
//                         job_close_date = "",

//                         job_parent_id = shipmentPk,
//                         job_parent_table_code = "SHP",
//                     });
//                     jobEntity.Id = await _repositoryService.JobJobRepository.InsertAndGetIdAsync(jobEntity);

//                 }
//                 #endregion

//                 #region 自动创建 CON 并绑定 SHP
//                 {
//                     var consol = new ConConsolCreateInput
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
//                         con_total_gw = shipmentEntity.shp_actual_weight,
//                         con_total_cbm = shipmentEntity.shp_actual_volume,
//                         con_total_packs = shipmentEntity.shp_total_package_count,
//                         con_delivery_mode = shipmentEntity.shp_delivery_mode,
//                         con_carrier = shipmentEntity.shp_preferred_carrier,
//                         con_so_confirm_date = shipmentEntity.shp_so_confirm_date,
//                         con_vgm_cut_off_date = shipmentEntity.shp_vgm_cut_off_date,
//                         con_doc_cut_off_date = shipmentEntity.shp_doc_cut_off_date,
//                         con_port_cargo_cut_off_date = shipmentEntity.shp_port_cargo_cut_off_date,
//                         con_gate_in = shipmentEntity.shp_gate_in,
//                         con_vgm_weight = shipmentEntity.shp_vgm_weight,
//                         con_vgm_weight_unit = shipmentEntity.shp_vgm_weight_unit,

//                         shipment_pks = new List<string> { shipmentPk }
//                     };

//                     await _conConsolApplication.Create(consol);
//                 }
//                 #endregion
//             }


//             #region  JOB ADDRESS 
//             {
//                 await _appSqlServerRepository.ExecuteAsync(@"
// DELETE FROM add_job_address
// WHERE add_parent_id = @shipmentPk
//   AND add_parent_table_code = 'SHP'
//   AND add_address_type IN ('SHIPPER', 'CONSIGNEE', 'NOTIFY_PARTY', 'NOTIFY_PARTY2', 'PICKUP', 'DELIVERY')
// ", new { shipmentPk });

//                 var SaveAddressRecord = async (string shipmentPk, AddJobAddressCreateUpdateDtoInput addJobInput, string addressType) =>
//                 {
//                     if (string.IsNullOrWhiteSpace(addJobInput.add_address_name)
//                         && string.IsNullOrWhiteSpace(addJobInput.add_address1)
//                         && string.IsNullOrWhiteSpace(addJobInput.add_address2)
//                         && string.IsNullOrWhiteSpace(addJobInput.add_address3))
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
//                     addressEntity.add_parent_id = shipmentPk;
//                     addressEntity.add_parent_table_code = "SHP";
//                     addressEntity.add_country_code = NormalizeInput(addJobInput.add_country_code)?.ToUpperInvariant();
//                     await _repositoryService.AddJobAddressRepository.InsertAndGetIdAsync(addressEntity);
//                 };
//                 // shipper  
//                 if (input.shipper != null)
//                 {
//                     await SaveAddressRecord(shipmentPk, input.shipper, "SHIPPER");
//                 }
//                 // consignee 
//                 if (input.consignee != null)
//                 {
//                     await SaveAddressRecord(shipmentPk, input.consignee, "CONSIGNEE");
//                 }
//                 // notify_party 
//                 if (input.notify_party != null)
//                 {
//                     await SaveAddressRecord(shipmentPk, input.notify_party, "NOTIFY_PARTY");
//                 }
//                 // notify_party 
//                 if (input.notify_party2 != null)
//                 {
//                     await SaveAddressRecord(shipmentPk, input.notify_party2, "NOTIFY_PARTY2");
//                 }
//                 // pickup 
//                 if (input.pickup != null)
//                 {
//                     await SaveAddressRecord(shipmentPk, input.pickup, "PICKUP");
//                 }
//                 // delivery 
//                 if (input.delivery != null)
//                 {
//                     await SaveAddressRecord(shipmentPk, input.delivery, "DELIVERY");
//                 }
//             }
//             #endregion

//             #region  CTR_CONTAINER or PAC_JOB_PACKING
//             await _appSqlServerRepository.ExecuteAsync(@"
// DELETE FROM ctr_container 
// WHERE ctr_shipment = @shipmentPk
// ", new { shipmentPk });

//             await _appSqlServerRepository.ExecuteAsync(@"
// DELETE FROM pac_job_packing 
// WHERE pac_shp = @shipmentPk
// ", new { shipmentPk });


//             foreach (var item in input.pac_list)
//             {
//                 item.Id = 0;
//                 item.pac_is_active = 1;
//                 item.pac_shp = shipmentPk;
//                 item.pac_bkg = null;
//                 item.pac_ref_number = shp_consign_no;

//                 var packingEntity = ObjectMapper.Map<PAC_JOB_PACKING>(item);
//                 await _repositoryService.PacJobPackingRepository.InsertAndGetIdAsync(packingEntity);
//             }

//             #endregion

//             #region JOB PO
//             {
//                 await _repositoryService.JobPoRepository.DeleteAsync(a => a.shipment_pk == shipmentPk);
//                 //add Job PO
//                 foreach (var inputJobPoItem in input.po_lines_list)
//                 {
//                     var jobPoEntity = new JOB_PO
//                     {
//                         pk = Guid.NewGuid().ToString(),
//                         shipment_pk = shipmentPk,
//                         po_number = inputJobPoItem.po_number,
//                         item_no = inputJobPoItem.item_no,
//                         ref_no = inputJobPoItem.ref_no,
//                         desc = inputJobPoItem.desc,
//                         qty = inputJobPoItem.qty,
//                         package = inputJobPoItem.package,
//                         packtype = inputJobPoItem.packtype,
//                         weight = inputJobPoItem.weight,
//                         cbm = inputJobPoItem.cbm,
//                         po_head_pk = inputJobPoItem.po_head_pk,
//                     };
//                     //add
//                     await _repositoryService.JobPoRepository.InsertAsync(jobPoEntity);
//                 }
//             }
//             #endregion

//             #region JOB NOTES
//             {
//                 await _repositoryService.JobNotesRepository.DeleteAsync(a =>
//                         a.related_key == shipmentPk && a.parent_table == "SHP");

//                 var list = ObjectMapper.Map<List<JOB_NOTES>>(input.notes_list);
//                 foreach (var jobNote in list)
//                 {
//                     jobNote.related_key = shipmentPk;
//                     jobNote.parent_table = "SHP";
//                     await _repositoryService.JobNotesRepository.InsertAsync(jobNote);
//                 }
//             }
//             #endregion

//             #region job doc data
//             await _repositoryService.JobDocDataRepository.DeleteAsync(a =>
//                     a.related_key == shipmentPk && a.parent_table == "SHP");
//             var jobDocDataEntity = ObjectMapper.Map<JOB_DOC_DATA>(input.doc_data);
//             jobDocDataEntity.Id = 0;
//             jobDocDataEntity.pk = Guid.NewGuid().ToString();
//             jobDocDataEntity.related_key = shipmentPk;
//             jobDocDataEntity.parent_table = "SHP";
//             await _repositoryService.JobDocDataRepository.InsertAsync(jobDocDataEntity);

//             #endregion

//             return new ShipmentSaveOutput
//             {
//                 Id = shipmentId,
//                 pk = shipmentPk,
//                 shp_consign_no = shp_consign_no,
//             };
//         }
//         public async Task<ShipmentPoDetailsUploadPoXlsxOutput> UploadPoXlsx(string fileName, byte[] input)
//         {
//             var dtolist = new List<ShipmentPoDetailsUploadPoXlsxOutputDto>();

//             using (MemoryStream stream = new MemoryStream(input))
//             {
//                 using (var package = new ExcelPackage(stream))
//                 {
//                     // 获取Excel工作簿中的第一个工作表
//                     ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

//                     // 遍历工作表中的所有行和列
//                     for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
//                     {
//                         var item = new ShipmentPoDetailsUploadPoXlsxOutputDto();

//                         item.po_number = worksheet.Cells[row, 2].Value.ToString();
//                         item.item_no = worksheet.Cells[row, 3].Value.ToString();
//                         item.ref_no = worksheet.Cells[row, 4].Value.ToString();
//                         item.desc = worksheet.Cells[row, 5].Value.ToString();
//                         item.qty = !string.IsNullOrWhiteSpace(worksheet.Cells[row, 6].Value.ToString()) ? Convert.ToInt32(worksheet.Cells[row, 6].Value.ToString()) : 0;
//                         item.package = !string.IsNullOrWhiteSpace(worksheet.Cells[row, 7].Value.ToString()) ? Convert.ToInt32(worksheet.Cells[row, 7].Value.ToString()) : 0;
//                         item.packtype = worksheet.Cells[row, 8].Value.ToString();
//                         item.weight = !string.IsNullOrWhiteSpace(worksheet.Cells[row, 9].Value.ToString()) ? Convert.ToDecimal(worksheet.Cells[row, 9].Value.ToString()) : 0;
//                         item.cbm = !string.IsNullOrWhiteSpace(worksheet.Cells[row, 10].Value.ToString()) ? Convert.ToDecimal(worksheet.Cells[row, 10].Value.ToString()) : 0;

//                         dtolist.Add(item);
//                     }
//                 }
//             }
//             await Task.CompletedTask;
//             return new ShipmentPoDetailsUploadPoXlsxOutput
//             {
//                 list = dtolist
//             };
//         }

//         public async Task<byte[]> Export(ShipmentTblInput input)
//         {
//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;
//             whereIf += TblBuildWhere(input.filters, dp);

//             var sql = @$"
// SELECT t.*
// FROM shp_shipment t
// where 1 = 1
//     AND t.shp_is_cancelled = 0
//     AND t.shp_is_forward_registered = 1
//     {whereIf}
// ";

//             var orderBy = @"ORDER BY t.id desc";

//             var pageSql = @$"
// {sql}
// {orderBy}
// OFFSET @skipCount ROWS FETCH NEXT @takeCount ROWS ONLY
// ";
//             dp.Add("skipCount", input.SkipCount);
//             dp.Add("takeCount", input.MaxResultCount);

//             var list = await _appSqlServerRepository.QueryAsync<ShipmentTblOutputDto>(pageSql, dp);

//             var pk_list = list.Select(a => a.pk).Distinct().ToArray();
//             var addrs = new List<AddJobAddressDtoOutput>();
//             var packings = new List<PacJobPackingDtoOutput>();

//             if (pk_list.Length > 0)
//             {
//                 var mmSql = @"
// SELECT t.*
// FROM add_job_address t
// where 1 = 1
//     AND t.add_is_active = 1
//     AND t.add_parent_table_code ='SHP'
//     AND t.add_parent_id in @pks;

// SELECT t.*
// FROM pac_job_packing t
// where 1 = 1
//     AND t.pac_is_active = 1
//     AND t.pac_shp IN  @pks;
// ";

//                 using (var ggg = await _appSqlServerRepository.QueryMultipleAsync(mmSql, new
//                 {
//                     pks = pk_list
//                 }))
//                 {
//                     addrs = ggg.Read<AddJobAddressDtoOutput>().ToList();
//                     packings = ggg.Read<PacJobPackingDtoOutput>().ToList();
//                 }
//             }
//             foreach (var ll in list)
//             {
//                 if (addrs.Any(a => a.add_address_type == "SHIPPER"))
//                 {
//                     ll.shipper = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "SHP"
//                         && a.add_address_type == "SHIPPER");
//                 }
//                 if (addrs.Any(a => a.add_address_type == "CONSIGNEE"))
//                 {
//                     ll.consignee = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "SHP"
//                         && a.add_address_type == "CONSIGNEE");
//                 }
//                 if (addrs.Any(a => a.add_address_type == "NOTIFY_PARTY"))
//                 {
//                     ll.notify_party = addrs.FirstOrDefault(a => a.add_parent_id == ll.pk
//                         && a.add_parent_table_code == "SHP"
//                         && a.add_address_type == "NOTIFY_PARTY");
//                 }
//                 ll.pac_list = packings.Where(a => a.pac_shp == ll.pk).ToList();
//             }

//             using (var package = new ExcelPackage())
//             {
//                 var worksheet = package.Workbook.Worksheets.Add("Shipments");

//                 // Add header row
//                 worksheet.Cells[1, 1].Value = "Shipment No";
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
//                     worksheet.Cells[i + 2, 1].Value = item.shp_consign_no;
//                     worksheet.Cells[i + 2, 2].Value = item.shipper?.add_address_name;
//                     worksheet.Cells[i + 2, 3].Value = item.consignee?.add_address_name;
//                     worksheet.Cells[i + 2, 4].Value = item.shp_origin;
//                     worksheet.Cells[i + 2, 5].Value = item.shp_destination;
//                     worksheet.Cells[i + 2, 6].Value = item.shp_etd;
//                     worksheet.Cells[i + 2, 7].Value = item.shp_eta;
//                     worksheet.Cells[i + 2, 8].Value = item.shp_transport_mode;
//                     worksheet.Cells[i + 2, 9].Value = item.shp_packing_mode;
//                     worksheet.Cells[i + 2, 10].Value = item.shp_actual_weight;
//                     worksheet.Cells[i + 2, 11].Value = item.shp_actual_volume;
//                     worksheet.Cells[i + 2, 12].Value = item.shp_actual_chargeable;
//                     worksheet.Cells[i + 2, 13].Value = item.shp_total_package_count;
//                     worksheet.Cells[i + 2, 14].Value = item.shp_inco;
//                     worksheet.Cells[i + 2, 15].Value = item.shp_freight_terms;
//                 }

//                 // Auto fit columns
//                 worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

//                 return package.GetAsByteArray();
//             }
//         }


//         public async Task<ShipmentQueryConsolRoutingOutput> QueryConsolRouting(ShipmentQueryConsolRoutingInput input)
//         {
//             var output = new ShipmentQueryConsolRoutingOutput();
//             input ??= new ShipmentQueryConsolRoutingInput();
//             if (string.IsNullOrWhiteSpace(input.consol_pk))
//             {
//                 return output;
//             }
//             var list = await _appSqlServerRepository.QueryAsync<ShipmentQueryConsolRoutingDto>(@"
// SELECT
//   c.con_unique_consign_ref,
//   r.*
// FROM
//   ROUTING r
//   INNER JOIN CON_CONSOL c ON c.pk = r.routing_parent_pk
// WHERE
//   1 = 1
//   AND r.routing_is_active = 1
//   AND r.routing_parent_type = 'CON'
//   AND r.routing_parent_pk = @consol_pk
// ORDER BY
//   r.routing_leg_order ASC
// ", new { input.consol_pk });

//             output.list = list.AsList();
//             return output;
//         }

//         public async Task ChangeJobStataus(ShipmentChangeJobStatausInput input)
//         {
//             input ??= new ShipmentChangeJobStatausInput();
//             if (string.IsNullOrWhiteSpace(input.shipment_pk))
//             {
//                 throw new AppException("Shipment PK not NULL");
//             }
//             if (string.IsNullOrWhiteSpace(input.job_status))
//             {
//                 throw new AppException("Job Status not null");
//             }
//             var userSession = await _sessionManager.UserSession();
//             if (string.IsNullOrWhiteSpace(userSession?.branch_pk))
//             {
//                 throw new AppException("Branch not found.");
//             }
//             var shipment = await _repositoryService.ShpShipmentRepository.GetAllReadonly()
//                     .FirstOrDefaultAsync(x => x.pk == input.shipment_pk
//                         && x.shp_is_cancelled == 0);
//             if (shipment == null)
//             {
//                 throw new AppException("Shipment not found.");
//             }
//             var userBranchPk = userSession.branch_pk;

//             var currentJob = await _repositoryService.JobJobRepository.GetAll()
//                       .Where(x => x.job_parent_id == input.shipment_pk
//                                   && x.job_parent_table_code == "SHP"
//                                   && x.job_branch == userBranchPk
//                                   && x.job_is_active == 1)
//                       .FirstOrDefaultAsync();
//             if (currentJob == null)
//             {
//                 // 创建 JOB
//                 var sourceJob = await _repositoryService.JobJobRepository.GetAll()
//                                .Where(x => x.job_parent_id == input.shipment_pk
//                                            && x.job_parent_table_code == "SHP"
//                                            && x.job_is_active == 1)
//                                .FirstOrDefaultAsync();

//                 if (sourceJob == null)
//                     throw new AppException(L("JobNotFound"));

//                 // 根据 branch 的 home_port 前2位与 shipment 的 origin/destination 前2位比较，判断 job_direction
//                 var branch = await _repositoryService.SysBranchRepository.GetAllReadonly()
//                     .FirstOrDefaultAsync(x => x.pk == userBranchPk);
//                 var homePortPrefix = branch?.home_port?.Length >= 2 ? branch.home_port.Substring(0, 2).ToUpperInvariant() : "";

//                 var originPrefix = !string.IsNullOrWhiteSpace(shipment.shp_origin) && shipment.shp_origin.Length >= 2 ?
//                     shipment.shp_origin.Substring(0, 2).ToUpperInvariant() : "";
//                 var destinationPrefix = !string.IsNullOrWhiteSpace(shipment.shp_destination) && shipment.shp_destination.Length >= 2 ?
//                     shipment.shp_destination.Substring(0, 2).ToUpperInvariant() : "";

//                 string jobDirection;
//                 if (!string.IsNullOrEmpty(homePortPrefix) && homePortPrefix == originPrefix)
//                     jobDirection = "EXP";
//                 else if (!string.IsNullOrEmpty(homePortPrefix) && homePortPrefix == destinationPrefix)
//                     jobDirection = "IMP";
//                 else
//                     jobDirection = "IMP"; // 默认 IMP

//                 var newJob = new JobJobCreateUpdateDtoInput
//                 {
//                     pk = Guid.NewGuid().ToString(),
//                     job_parent_id = sourceJob.job_parent_id,
//                     job_parent_table_code = sourceJob.job_parent_table_code,
//                     job_job_num = sourceJob.job_job_num,
//                     job_direction = jobDirection,
//                     job_job_local_reference = sourceJob.job_job_local_reference,
//                     job_ar_invoice_reference = sourceJob.job_ar_invoice_reference,
//                     job_quote_number = sourceJob.job_quote_number,
//                     job_is_profit_share_posted = sourceJob.job_is_profit_share_posted,
//                     job_local_charges_addr = sourceJob.job_local_charges_addr,
//                     job_local_billing_contact = sourceJob.job_local_billing_contact,
//                     job_agent_collect_addr = sourceJob.job_agent_collect_addr,
//                     job_profit_share_invoice = sourceJob.job_profit_share_invoice,
//                     job_branch = userBranchPk,
//                     job_department = sourceJob.job_department,
//                     job_company = sourceJob.job_company,
//                     job_hold_reason = sourceJob.job_hold_reason,
//                     job_status = input.job_status,
//                 };
//                 var ee = ObjectMapper.Map<JOB_JOB>(newJob);
//                 ee.Id = await _repositoryService.JobJobRepository.InsertAndGetIdAsync(ee);
//             }
//             else
//             {
//                 currentJob.job_status = input.job_status;
//                 await _repositoryService.JobJobRepository.UpdateAsync(currentJob);
//             }
//         }

//         public async Task SendHouseBillEmail(ShipmentSendHouseBillEmailInput input)
//         {
//             await _backgroundJobManager.EnqueueAsync<SendHouseBillEmailJob, SendHouseBillEmailJobArgs>(new SendHouseBillEmailJobArgs
//             {
//                 shipment_pk = input.shipment_pk,
//                 template_code = input.template_code,
//                 user_id = AbpSession.UserId
//             });
//         }
//     }
// }
