// using SjcEBooking.Application.Consol.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using Abp.Application.Services.Dto;
// using Facade;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.Common;
// using SjcEBooking.DomainService.Authorization.Session;
// using SjcEBooking.DomainService.Sequence;
// using Dapper;
// using SjcEBooking.Application.Common.Dto;

// namespace SjcEBooking.Application.Consol
// {
//     /// <summary>
//     /// consol 应用服务实现
//     /// </summary>
//     public class ConConsolApplication : SjcEBookingApplicationBase, IConConsolApplication
//     {
//         private readonly IConConsolRepository _conConsolRepository;
//         private readonly IAddJobAddressRepository _addJobAddressRepository;
//         private readonly ICslConShipRepository _conShipRepository;
//         private readonly IShpShipmentRepository _shipmentRepository;
//         private readonly IAppSqlServerRepository _appSqlServerRepository;
//         private readonly IRoutingRepository _routingRepository;
//         private readonly IJobDocDataRepository _jobDocDataRepository;
//         private readonly ICtrContainerRepository _ctrContainerRepository;
//         private readonly IPacJobPackingRepository _pacJobPackingRepository;
//         private readonly ISequenceService _sequenceService;
//         private readonly ISessionManager _sessionManager;

//         public ConConsolApplication(IConConsolRepository conConsolRepository,
//             IAddJobAddressRepository addJobAddressRepository,
//             ICslConShipRepository conShipRepository,
//             IShpShipmentRepository shipmentRepository,
//             IAppSqlServerRepository appSqlServerRepository,
//             IRoutingRepository routingRepository,
//             IJobDocDataRepository jobDocDataRepository,
//             ICtrContainerRepository ctrContainerRepository,
//             IPacJobPackingRepository pacJobPackingRepository,
//             ISequenceService sequenceService,
//             ISessionManager sessionManager
//         )
//         {
//             _conConsolRepository = conConsolRepository;
//             _addJobAddressRepository = addJobAddressRepository;
//             _conShipRepository = conShipRepository;
//             _shipmentRepository = shipmentRepository;
//             _appSqlServerRepository = appSqlServerRepository;
//             _routingRepository = routingRepository;
//             _jobDocDataRepository = jobDocDataRepository;
//             _ctrContainerRepository = ctrContainerRepository;
//             _pacJobPackingRepository = pacJobPackingRepository;
//             _sequenceService = sequenceService;
//             _sessionManager = sessionManager;
//         }

//         private static string QueryPageBuildWhere(List<QueryFilterDto> filters, Dapper.DynamicParameters dp)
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
//                         if (item.key == "con_etd")
//                         {
//                             parts.Add($" AND CAST(t.con_etd AS DATETIME2) >= CAST({paramNameStart} AS DATETIME2) ");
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
//                         if (item.key == "con_etd")
//                         {
//                             parts.Add($" AND CAST(t.con_etd AS DATETIME2) < DATEADD(DAY, 1, CAST({paramNameEnd} AS DATETIME2)) ");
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
//         /// <summary>
//         /// 分页查询 Consol 列表
//         /// </summary>
//         public async Task<PagedResultDto<ConConsolDtoOutput>> QueryPage(ConConsolQueryInput input)
//         {
//             input ??= new ConConsolQueryInput();
//             input.filters ??= new List<Common.Dto.QueryFilterDto>();
//             var output = new PagedResultDto<ConConsolDtoOutput>();

//             var userSession = await _sessionManager.UserSession();
//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;
//             var userBranchPk = userSession?.branch_pk;
//             var jobBranchPks = userSession.branch_list.Select(a => a.branch_pk);
//             if (jobBranchPks.Any())
//             {
//                 whereIf += @"
//   AND EXISTS (
//     SELECT
//       1
//     FROM
//       csl_con_ship s
//     WHERE
//       s.csl_consol = t.pk
//       AND EXISTS (
//         SELECT
//           1
//         FROM
//           shp_shipment s1
//         WHERE
//           s1.pk = s.csl_shipment
//           AND s1.shp_is_cancelled = 0
//           AND EXISTS (
//             SELECT
//               1
//             FROM
//               job_job t1
//             WHERE
//               1 = 1
//               AND t1.job_is_active = 1
//               AND t1.job_parent_table_code = 'SHP'
//               AND t1.job_parent_id = s1.pk
//               AND t1.job_branch IN @branchPks
//           )
//       )
//   )
// ";
//                 dp.Add("branchPks", jobBranchPks.ToArray());
//             }
//             else
//             {
//                 return output;
//             }
//             whereIf += QueryPageBuildWhere(input.filters, dp);
//             var sql = @$"
// SELECT t.*
// FROM con_consol t
// where 1 = 1
//     AND t.con_is_cancelled = 0
//     {whereIf}
// ";
//             var orderBy = @"ORDER BY t.id desc";

//             var totalSql = @$"
// SELECT COUNT(*)
// FROM con_consol t
// where 1 = 1
//     AND t.con_is_cancelled = 0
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
//             var list = new List<ConConsolDtoOutput>();
//             using (var multi = await _appSqlServerRepository.QueryMultipleAsync($@"
// {totalSql};
// {pageSql}             
// ", dp))
//             {
//                 var _total = await multi.ReadFirstAsync<int>();
//                 var _list = await multi.ReadAsync<ConConsolDtoOutput>();

//                 total = _total;
//                 list = _list.AsList();
//             }

//             output.Items = list;
//             output.TotalCount = total;
//             return output;

//             // var query = _conConsolRepository.GetAll()
//             //     .Where(x => x.con_create_branch == userBranchPk)
//             //     .ApplyFilters(input.filters, new HashSet<string>
//             //     {
//             //         "con_master_bill_num", "con_consol_status", "con_transport_mode",
//             //         "con_consol_mode", "con_is_cancelled", "con_booking_reference",
//             //         "con_load_port", "con_discharge_port"
//             //     });

//             // var totalCount = await query.CountAsync();

//             // // if (!string.IsNullOrWhiteSpace(input.Sorting) &&
//             // //     input.Sorting.Contains("ASC", StringComparison.OrdinalIgnoreCase))
//             // // {
//             // //     query = query.OrderBy(x => x.Id);
//             // // }
//             // // else
//             // // {
//             // query = query.OrderByDescending(x => x.Id);
//             // // }

//             // var items = query
//             //     .Skip(input.SkipCount)
//             //     .Take(input.MaxResultCount)
//             //     .ToList();

//             // var dtos = items.Select(x => ObjectMapper.Map<ConConsolDtoOutput>(x)).ToList();

//             // return new PagedResultDto<ConConsolDtoOutput>
//             // {
//             //     TotalCount = totalCount,
//             //     Items = dtos
//             // };
//         }


//         public async Task<ConConsolQueryDtoOutput> GetById(long id)
//         {
//             // 1 查询主表
//             var entity = await _conConsolRepository.FirstOrDefaultAsync(x => x.Id == id);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             var output = ObjectMapper.Map<ConConsolQueryDtoOutput>(entity);

//             // 2 查询 Local Agent
//             var localAgent = await _addJobAddressRepository.FirstOrDefaultAsync(x =>
//                 x.add_parent_id == entity.pk &&
//                 x.add_parent_table_code == "CON" &&
//                 x.add_is_active == 1 &&
//                 x.add_address_type == "LOCAL_AGENT"
//             );

//             // 3 查询 Overseas Agent
//             var overseasAgent = await _addJobAddressRepository.FirstOrDefaultAsync(x =>
//                 x.add_parent_id == entity.pk &&
//                 x.add_parent_table_code == "CON" &&
//                 x.add_is_active == 1 &&
//                 x.add_address_type == "OVERSEAS_AGENT"
//             );

//             output.local_agent = ObjectMapper.Map<AddJobAddressDtoOutput>(localAgent);
//             output.overseas_agent = ObjectMapper.Map<AddJobAddressDtoOutput>(overseasAgent);

//             // 查询 Doc Data
//             var docData = await _jobDocDataRepository.FirstOrDefaultAsync(x =>
//                 x.related_key == entity.pk && x.parent_table == "CON");
//             if (docData != null)
//             {
//                 output.doc_data = ObjectMapper.Map<JobDocDataDtoOutput>(docData);
//             }

//             // 4️ 查询子表关联
//             var conShips = await _conShipRepository
//                 .GetAllListAsync(x => x.csl_consol == entity.pk);

//             if (!conShips.Any())
//                 return output;

//             var shipmentPks = conShips.Select(x => x.csl_shipment).ToList();

//             // 5️ 查询所有 Shipment
//             var shipments = await _shipmentRepository.GetAllReadonly()
//                     .Where(x => shipmentPks.Contains(x.pk) && x.shp_is_cancelled == 0)
//                     .ToListAsync();

//             // 查询每个 Shipment 对应的 Container 数量（从 PAC_JOB_PACKING 取，通过 pac_shp 关联 shipment）
//             var packings = await _pacJobPackingRepository.GetAllReadonly()
//                     .Where(x => x.pac_is_active == 1 && shipmentPks.Contains(x.pac_shp))
//                     .GroupBy(x => x.pac_shp)
//                     .Select(g => new { shipment_pk = g.Key, container_count = g.Sum(c => c.pac_container_count ?? 0) })
//                     .ToListAsync();
//             var containerCountMap = packings.ToDictionary(x => x.shipment_pk, x => (int?)x.container_count);

//             var routing = await _routingRepository.GetAllReadonly()
//                     .Where(x => x.routing_is_active == 1
//                             && x.routing_parent_type == "CON"
//                             && x.routing_parent_pk == entity.pk)
//                     .ToListAsync();
//             output.routing_list = ObjectMapper.Map<List<RoutingDtoOutput>>(routing);
//             var shipmentDtos = new List<ConShipmentDto>();

//             foreach (var shipment in shipments)
//             {
//                 var dto = ObjectMapper.Map<ConShipmentDto>(shipment);

//                 // 填充 Container Count
//                 dto.container_count = containerCountMap.TryGetValue(shipment.pk, out var cnt) ? cnt : 0;

//                 // 6️  查询 Shipper
//                 var shipper = await _addJobAddressRepository.FirstOrDefaultAsync(x =>
//                     x.add_parent_id == shipment.pk &&
//                     x.add_parent_table_code == "SHP" &&
//                     x.add_address_type == "SHIPPER" &&
//                     x.add_is_active == 1
//                 );

//                 // 7️  查询 Consignee
//                 var consignee = await _addJobAddressRepository.FirstOrDefaultAsync(x =>
//                     x.add_parent_id == shipment.pk &&
//                     x.add_parent_table_code == "SHP" &&
//                     x.add_address_type == "CONSIGNEE" &&
//                     x.add_is_active == 1
//                 );

//                 dto.shipperName = shipper?.add_address_name;
//                 dto.consigneeName = consignee?.add_address_name;

//                 shipmentDtos.Add(dto);
//             }

//             output.shipments = shipmentDtos;

//             // 查询 Doc Data
//             var cc = await _ctrContainerRepository.GetAllReadonly()
//                 .Where(x => x.ctr_consol == entity.pk && x.ctr_is_active == 1)
//                 .ToListAsync();
//             if (cc != null)
//             {
//                 output.container_list = ObjectMapper.Map<List<CtrContainerDtoOutput>>(cc);
//             }
//             return output;
//         }

//         /// <summary>
//         /// 创建 Consol
//         /// </summary>
//         public async Task<ConConsolDtoOutput> Create(ConConsolCreateInput input)
//         {
//             input ??= new ConConsolCreateInput();
//             input.local_agent ??= new AddJobAddressCreateUpdateDtoInput();
//             input.overseas_agent ??= new AddJobAddressCreateUpdateDtoInput();
//             input.routing_list ??= new List<RoutingCreateUpdateDtoInput>();
//             input.doc_data ??= new JobDocDataCreateUpdateDtoInput();
//             input.container_list ??= new List<CtrContainerCreateUpdateDtoInput>();

//             // =============================
//             // 1️ 创建 Consol 主表
//             // =============================
//             var consol = ObjectMapper.Map<CON_CONSOL>(input);
//             consol.pk = Guid.NewGuid().ToString();
//             consol.con_is_cancelled = 0;
//             var sequence = await _sequenceService.GenerateAsync("CON");
//             // var sequence = await _appSqlServerRepository.ExecuteScalarAsync<long>("SELECT NEXT VALUE FOR seq_s");
//             consol.con_unique_consign_ref = sequence; //$"J{sequence:D8}";// Ex. J00000001 
//             consol.Id = await _conConsolRepository.InsertAndGetIdAsync(consol);
//             // =============================
//             // 2️ 创建 Local Agent
//             // =============================
//             if (input.local_agent != null)
//             {
//                 if (string.IsNullOrWhiteSpace(input.local_agent.add_address_name)
//                         && string.IsNullOrWhiteSpace(input.local_agent.add_address1)
//                         && string.IsNullOrWhiteSpace(input.local_agent.add_address2)
//                         && string.IsNullOrWhiteSpace(input.local_agent.add_address3))
//                 {
//                 }
//                 else
//                 {
//                     var localAgent = CreateAddress(input.local_agent, consol.pk, "LOCAL_AGENT");
//                     localAgent.Id = await _addJobAddressRepository.InsertAndGetIdAsync(localAgent);
//                 }
//             }

//             // =============================
//             // 3️ 创建 Overseas Agent
//             // =============================
//             if (input.overseas_agent != null)
//             {
//                 if (string.IsNullOrWhiteSpace(input.overseas_agent.add_address_name)
//                         && string.IsNullOrWhiteSpace(input.overseas_agent.add_address1)
//                         && string.IsNullOrWhiteSpace(input.overseas_agent.add_address2)
//                         && string.IsNullOrWhiteSpace(input.overseas_agent.add_address3))
//                 {
//                 }
//                 else
//                 {
//                     var overseas = CreateAddress(input.overseas_agent, consol.pk, "OVERSEAS_AGENT");
//                     overseas.Id = await _addJobAddressRepository.InsertAndGetIdAsync(overseas);
//                 }
//             }

//             // =============================
//             // 4️创建 Shipment 关联 + 自动汇总
//             // =============================
//             decimal totalWeight = 0;
//             decimal totalVolume = 0;
//             int totalPacks = 0;
//             if (input.shipment_pks != null && input.shipment_pks.Any())
//             {
//                 var shipments = await _shipmentRepository
//                     .GetAll()
//                     .Where(x => input.shipment_pks.Contains(x.pk))
//                     .ToListAsync();
//                 foreach (var shipment in shipments)
//                 {
//                     // 防止重复挂载
//                     var exists = await _conShipRepository.GetAllReadonly()
//                         .FirstOrDefaultAsync(x => x.csl_shipment == shipment.pk);
//                     if (exists != null)
//                         throw new AppException($"Shipment {shipment.shp_consign_no} already attached");
//                     var conShip = new CSL_CON_SHIP
//                     {
//                         pk = Guid.NewGuid().ToString(),
//                         csl_consol = consol.pk,
//                         csl_shipment = shipment.pk
//                     };
//                     conShip.Id = await _conShipRepository.InsertAndGetIdAsync(conShip);
//                     // 自动汇总
//                     totalWeight += shipment.shp_actual_weight ?? 0;
//                     totalVolume += shipment.shp_actual_volume ?? 0;
//                     totalPacks += shipment.shp_total_package_count ?? 0;
//                 }
//             }

//             // =============================
//             // 5️更新主表汇总字段
//             // =============================
//             consol.con_total_shipmentcount = input.shipment_pks?.Count ?? 0;
//             consol.con_total_gw = totalWeight;
//             consol.con_total_cbm = totalVolume;
//             consol.con_total_packs = totalPacks;
//             // Chargeable 逻辑：前端传了就用前端的，否则取 GW 和 VW 的较大值
//             consol.con_consol_chargeable =
//                 input.con_consol_chargeable ?? Math.Max(totalWeight, totalVolume);

//             if (input.routing_list.Any())
//             {
//                 var i = 0;
//                 foreach (var rr in input.routing_list)
//                 {
//                     i++;
//                     var eee = ObjectMapper.Map<ROUTING>(rr);
//                     eee.Id = 0;
//                     eee.pk = null;
//                     eee.routing_is_active = 1;
//                     eee.routing_parent_type = "CON";
//                     eee.routing_parent_pk = consol.pk;
//                     eee.routing_leg_order = i;
//                     _ = await _routingRepository.InsertAndGetIdAsync(eee);
//                 }
//             }
//             else
//             {
//                 // =============================
//                 // 6️ 创建 Routing 记录（有挂载 Shipment 时才创建）
//                 // =============================
//                 if (input.shipment_pks != null && input.shipment_pks.Any())
//                 {
//                     var routing = new ROUTING
//                     {
//                         pk = Guid.NewGuid().ToString(),
//                         routing_is_active = 1,
//                         routing_parent_type = "CON",
//                         routing_parent_pk = consol.pk,
//                         routing_leg_order = 1,
//                         routing_transport_mode = consol.con_transport_mode,
//                         routing_transport_type = "Main",
//                         routing_vessel = consol.con_vessel,
//                         routing_voyage_flight = consol.con_voyage,
//                         routing_load_port = consol.con_load_port,
//                         routing_discharge_port = consol.con_discharge_port,
//                         routing_etd = consol.con_etd,
//                         routing_atd = string.Empty,
//                         routing_eta = consol.con_eta,
//                         routing_ata = string.Empty,
//                         routing_carrier = consol.con_carrier
//                     };
//                     routing.Id = await _routingRepository.InsertAndGetIdAsync(routing);
//                 }
//             }

//             #region job doc data
//             await _jobDocDataRepository.DeleteAsync(a =>
//                     a.related_key == consol.pk && a.parent_table == "CON");
//             var jobDocDataEntity = ObjectMapper.Map<JOB_DOC_DATA>(input.doc_data);
//             jobDocDataEntity.Id = 0;
//             jobDocDataEntity.pk = Guid.NewGuid().ToString();
//             jobDocDataEntity.related_key = consol.pk;
//             jobDocDataEntity.parent_table = "CON";
//             await _jobDocDataRepository.InsertAsync(jobDocDataEntity);
//             #endregion

//             #region  container 
//             await _ctrContainerRepository.DeleteAsync(a =>
//                 a.ctr_consol == consol.pk);
//             foreach (var cc in input.container_list)
//             {
//                 var ee = ObjectMapper.Map<CTR_CONTAINER>(cc);
//                 ee.Id = 0;
//                 ee.pk = Guid.NewGuid().ToString();
//                 ee.ctr_consol = consol.pk;
//                 ee.ctr_count = 1; // 默认 1
//                 await _ctrContainerRepository.InsertAsync(ee);
//             }
//             #endregion
//             return ObjectMapper.Map<ConConsolDtoOutput>(consol);

//         }

//         /// <summary>
//         /// 更新 Consol
//         /// </summary>
//         public async Task<ConConsolDtoOutput> Update(ConConsolUpdateInput input)
//         {
//             input ??= new ConConsolUpdateInput();
//             input.local_agent ??= new AddJobAddressCreateUpdateDtoInput();
//             input.overseas_agent ??= new AddJobAddressCreateUpdateDtoInput();
//             input.routing_list ??= new List<RoutingCreateUpdateDtoInput>();
//             input.doc_data ??= new JobDocDataCreateUpdateDtoInput();
//             input.container_list ??= new List<CtrContainerCreateUpdateDtoInput>();

//             // ==============================
//             // 1️更新主表
//             // ==============================
//             var entity = await _conConsolRepository
//                 .FirstOrDefaultAsync(x => x.pk == input.pk);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));
//             // 确保不变
//             input.con_unique_consign_ref = entity.con_unique_consign_ref;
//             ObjectMapper.Map(input, entity);
//             // ==============================
//             // 2️更新地址
//             // ==============================
//             await UpsertAddress(entity.pk, "CON", "LOCAL_AGENT", input.local_agent);
//             await UpsertAddress(entity.pk, "CON", "OVERSEAS_AGENT", input.overseas_agent);
//             // ==============================
//             // 3️更新 Shipment 关联
//             // ==============================
//             if (input.shipment_pks != null)
//             {
//                 // 先一次性查出是否被其他 Consol 占用
//                 var attachedToOther = await _conShipRepository
//                     .GetAll()
//                     .Where(x =>
//                         input.shipment_pks.Contains(x.csl_shipment)
//                         && x.csl_consol != entity.pk)
//                     .Select(x => x.csl_shipment)
//                     .ToListAsync();
//                 if (attachedToOther.Any())
//                 {
//                     throw new AppException(
//                         $"Shipment already attached: {string.Join(",", attachedToOther)}");
//                 }

//                 // 删除旧关联
//                 await _conShipRepository
//                     .DeleteAsync(x => x.csl_consol == entity.pk);
//                 // 创建新关联
//                 foreach (var shipmentPk in input.shipment_pks)
//                 {
//                     await _conShipRepository.InsertAsync(new CSL_CON_SHIP
//                     {
//                         pk = Guid.NewGuid().ToString(),
//                         csl_consol = entity.pk,
//                         csl_shipment = shipmentPk
//                     });
//                 }

//                 // ==============================
//                 // 4️自动重新汇总
//                 // ==============================
//                 var shipments = await _shipmentRepository
//                     .GetAll()
//                     .Where(x => input.shipment_pks.Contains(x.pk))
//                     .ToListAsync();
//                 entity.con_total_shipmentcount = shipments.Count;
//                 entity.con_total_gw = shipments.Sum(x => x.shp_actual_weight ?? 0);
//                 entity.con_total_cbm = shipments.Sum(x => x.shp_actual_volume ?? 0);
//                 entity.con_total_packs = shipments.Sum(x => x.shp_total_package_count ?? 0);
//                 // Chargeable 逻辑：前端传了就用前端的，否则取 GW 和 VW 的较大值
//                 entity.con_consol_chargeable =
//                     input.con_consol_chargeable ?? Math.Max(
//                         entity.con_total_gw ?? 0,
//                         entity.con_total_cbm ?? 0);
//             }

//             await _conConsolRepository.UpdateAsync(entity);

//             await _routingRepository.DeleteAsync(a => a.routing_parent_pk == entity.pk
//                     && a.routing_parent_type == "CON");

//             if (input.routing_list.Any())
//             {
//                 var i = 0;
//                 foreach (var rr in input.routing_list)
//                 {
//                     i++;
//                     var eee = ObjectMapper.Map<ROUTING>(rr);
//                     eee.Id = 0;
//                     eee.pk = null;
//                     eee.routing_is_active = 1;
//                     eee.routing_parent_type = "CON";
//                     eee.routing_parent_pk = entity.pk;
//                     eee.routing_leg_order = i;
//                     _ = await _routingRepository.InsertAndGetIdAsync(eee);
//                 }
//             }
//             else
//             {
//                 // =============================
//                 // 6️ 创建 Routing 记录（有挂载 Shipment 时才创建）
//                 // =============================
//                 if (input.shipment_pks != null && input.shipment_pks.Any())
//                 {
//                     var routing = new ROUTING
//                     {
//                         pk = Guid.NewGuid().ToString(),
//                         routing_is_active = 1,
//                         routing_parent_type = "CON",
//                         routing_parent_pk = entity.pk,
//                         routing_leg_order = 1,
//                         routing_transport_mode = entity.con_transport_mode,
//                         routing_transport_type = "Main",
//                         routing_vessel = entity.con_vessel,
//                         routing_voyage_flight = entity.con_voyage,
//                         routing_load_port = entity.con_load_port,
//                         routing_discharge_port = entity.con_discharge_port,
//                         routing_etd = entity.con_etd,
//                         routing_atd = string.Empty,
//                         routing_eta = entity.con_eta,
//                         routing_ata = string.Empty,
//                         routing_carrier = entity.con_carrier
//                     };
//                     routing.Id = await _routingRepository.InsertAndGetIdAsync(routing);
//                 }
//             }

//             #region job doc data
//             await _jobDocDataRepository.DeleteAsync(a =>
//                     a.related_key == entity.pk && a.parent_table == "CON");
//             var jobDocDataEntity = ObjectMapper.Map<JOB_DOC_DATA>(input.doc_data);
//             jobDocDataEntity.Id = 0;
//             jobDocDataEntity.pk = Guid.NewGuid().ToString();
//             jobDocDataEntity.related_key = entity.pk;
//             jobDocDataEntity.parent_table = "CON";
//             await _jobDocDataRepository.InsertAsync(jobDocDataEntity);
//             #endregion

//             #region  container 
//             await _ctrContainerRepository.DeleteAsync(a =>
//                 a.ctr_consol == entity.pk);
//             foreach (var cc in input.container_list)
//             {
//                 var ee = ObjectMapper.Map<CTR_CONTAINER>(cc);
//                 ee.Id = 0;
//                 ee.pk = Guid.NewGuid().ToString();
//                 ee.ctr_consol = entity.pk;
//                 ee.ctr_count = 1; // 默认 1
//                 await _ctrContainerRepository.InsertAsync(ee);
//             }
//             #endregion

//             return ObjectMapper.Map<ConConsolDtoOutput>(entity);
//         }

//         /// <summary>
//         /// 查询可挂载的 Shipment（未挂载、同 transport mode、同 origin/destination、ETD ±10天）
//         /// </summary>
//         public async Task<List<ConShipmentDto>> QueryMatchingShipments(MatchingShipmentQueryInput input)
//         {
//             var dp = new Dapper.DynamicParameters();

//             var sql = @"
// SELECT
//     s.pk,
//     s.shp_origin,
//     s.shp_consign_no,
//     s.shp_destination,
//     s.shp_house_bill,
//     s.shp_total_package_count,
//     s.shp_actual_weight,
//     s.shp_actual_volume,
//     s.shp_volume_weight,
//     s.shp_actual_chargeable,
//     s.shp_goods_value_currency,
//     ISNULL(ct.container_count, 0) AS container_count,
//     s.shp_etd,
//     shipper.add_address_name AS shipperName,
//     consignee.add_address_name AS consigneeName
// FROM [dbo].[shp_shipment] s
// LEFT JOIN [dbo].[add_job_address] shipper
//     ON shipper.add_parent_id = s.pk
//     AND shipper.add_parent_table_code = 'SHP'
//     AND shipper.add_address_type = 'SHIPPER'
//     AND shipper.add_is_active = 1
// LEFT JOIN [dbo].[add_job_address] consignee
//     ON consignee.add_parent_id = s.pk
//     AND consignee.add_parent_table_code = 'SHP'
//     AND consignee.add_address_type = 'CONSIGNEE'
//     AND consignee.add_is_active = 1
// LEFT JOIN (
//     SELECT pac_shp, SUM(ISNULL(pac_container_count, 0)) AS container_count
//     FROM [dbo].[pac_job_packing]
//     WHERE pac_is_active = 1
//     GROUP BY pac_shp
// ) ct ON ct.pac_shp = s.pk
// WHERE
//     s.shp_is_cancelled = 0
//     AND s.pk NOT IN (SELECT DISTINCT csl_shipment FROM [dbo].[csl_con_ship])";

//             if (!string.IsNullOrEmpty(input.con_transport_mode))
//             {
//                 dp.Add("transport_mode", input.con_transport_mode);
//                 sql += @"
//     AND s.shp_transport_mode = @transport_mode";
//             }

//             if (!string.IsNullOrEmpty(input.origin))
//             {
//                 dp.Add("origin", input.origin);
//                 sql += @"
//     AND s.shp_origin = @origin";
//             }

//             if (!string.IsNullOrEmpty(input.destination))
//             {
//                 dp.Add("destination", input.destination);
//                 sql += @"
//     AND s.shp_destination = @destination";
//             }

//             if (!string.IsNullOrEmpty(input.shipment_number))
//             {
//                 dp.Add("shipment_number", input.shipment_number);
//                 sql += @"
//     AND s.shp_consign_no = @shipment_number";
//             }

//             if (!string.IsNullOrEmpty(input.etd_from))
//             {
//                 dp.Add("etd_from", input.etd_from);
//                 sql += @"
//     AND CAST(s.shp_etd AS DATETIME2) >= CAST(@etd_from AS DATETIME2)";
//             }

//             if (!string.IsNullOrEmpty(input.etd_to))
//             {
//                 dp.Add("etd_to", input.etd_to);
//                 sql += @"
//     AND CAST(s.shp_etd AS DATETIME2) < DATEADD(DAY, 1, CAST(@etd_to AS DATETIME2))";
//             }

//             sql += @"
// ORDER BY s.shp_etd;";

//             Logger.Warn($"[QueryMatchingShipments] SQL: {sql}");
//             Logger.Warn($"[QueryMatchingShipments] Params: transport_mode={input.con_transport_mode}, origin={input.origin}, destination={input.destination}, shipment_number={input.shipment_number}, etd_from={input.etd_from}, etd_to={input.etd_to}");

//             var result = await _appSqlServerRepository.QueryAsync<ConShipmentDto>(sql, dp);

//             Logger.Warn($"[QueryMatchingShipments] Result count: {result?.Count() ?? 0}");

//             return result?.ToList() ?? new List<ConShipmentDto>();
//         }

//         private async Task UpsertAddress(string parentId, string tableCode, string addressType,
//             AddJobAddressCreateUpdateDtoInput input)
//         {
//             // 删除旧地址
//             await _addJobAddressRepository.DeleteAsync(x =>
//                 x.add_parent_id == parentId &&
//                 x.add_parent_table_code == tableCode &&
//                 x.add_address_type == addressType);

//             // 如果传入了新地址则创建
//             if (input != null)
//             {
//                 if (string.IsNullOrWhiteSpace(input.add_address_name)
//                         && string.IsNullOrWhiteSpace(input.add_address1)
//                         && string.IsNullOrWhiteSpace(input.add_address2)
//                         && string.IsNullOrWhiteSpace(input.add_address3))
//                 {
//                     return;
//                 }
//                 var address = ObjectMapper.Map<ADD_JOB_ADDRESS>(input);
//                 address.add_address_type = addressType;
//                 address.add_is_active = 1;
//                 address.add_parent_id = parentId;
//                 address.add_parent_table_code = tableCode;
//                 address.add_country_code = NormalizeInput(input.add_country_code)?.ToUpperInvariant();

//                 await _addJobAddressRepository.InsertAsync(address);
//             }
//         }

//         /// <summary>
//         /// 删除 Consol（软删除，同时清理关联数据）
//         /// </summary>
//         public async Task Delete(long id)
//         {
//             var entity = await _conConsolRepository.FirstOrDefaultAsync(x => x.Id == id);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             using (var unitOfWork = UnitOfWorkManager.Begin())
//             {
//                 // 删除关联地址（Local Agent + Overseas Agent）
//                 await _addJobAddressRepository.DeleteAsync(x =>
//                     x.add_parent_id == entity.pk &&
//                     x.add_parent_table_code == "CON");

//                 // 删除 Shipment 关联
//                 await _conShipRepository.DeleteAsync(x => x.csl_consol == entity.pk);

//                 // 删除 Routing 记录
//                 await _routingRepository.DeleteAsync(x =>
//                     x.routing_parent_pk == entity.pk &&
//                     x.routing_parent_type == "CON");

//                 // 删除 Doc Data
//                 await _jobDocDataRepository.DeleteAsync(x =>
//                     x.related_key == entity.pk &&
//                     x.parent_table == "CON");

//                 // 删除主表
//                 await _conConsolRepository.DeleteAsync(x => x.Id == id);

//                 await unitOfWork.CompleteAsync();
//             }
//         }

//         /// <summary>
//         /// 根据业务主键删除 Consol（软删除，同时清理关联数据）
//         /// </summary>
//         public async Task DeleteByPk(string pk)
//         {
//             var entity = await _conConsolRepository.FirstOrDefaultAsync(x => x.pk == pk);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             using (var unitOfWork = UnitOfWorkManager.Begin())
//             {
//                 // 删除关联地址（Local Agent + Overseas Agent）
//                 await _addJobAddressRepository.DeleteAsync(x =>
//                     x.add_parent_id == entity.pk &&
//                     x.add_parent_table_code == "CON");

//                 // 删除 Shipment 关联
//                 await _conShipRepository.DeleteAsync(x => x.csl_consol == entity.pk);

//                 // 删除 Routing 记录
//                 await _routingRepository.DeleteAsync(x =>
//                     x.routing_parent_pk == entity.pk &&
//                     x.routing_parent_type == "CON");

//                 // 删除 Doc Data
//                 await _jobDocDataRepository.DeleteAsync(x =>
//                     x.related_key == entity.pk &&
//                     x.parent_table == "CON");

//                 // 删除主表
//                 await _conConsolRepository.DeleteAsync(x => x.pk == pk);

//                 await unitOfWork.CompleteAsync();
//             }
//         }

//         /// <summary>
//         /// 根据 Shipment PK 获取关联的 Consol
//         /// </summary>
//         public async Task<ConConsolDtoOutput> GetByShipmentPk(string shipmentPk)
//         {
//             var conShip = await _conShipRepository
//                 .FirstOrDefaultAsync(x => x.csl_shipment == shipmentPk);
//             if (conShip == null)
//                 return null;

//             var entity = await _conConsolRepository
//                 .FirstOrDefaultAsync(x => x.pk == conShip.csl_consol);
//             return entity == null ? null : ObjectMapper.Map<ConConsolDtoOutput>(entity);
//         }

//         /// <summary>
//         /// 绑定子表（挂载 Shipment 到 Consol）
//         /// </summary>
//         public async Task<ConConsolQueryDtoOutput> AttachShipments(ConConsolShipmentInput input)
//         {
//             using (var unitOfWork = UnitOfWorkManager.Begin())
//             {
//                 var entity = await _conConsolRepository
//                     .FirstOrDefaultAsync(x => x.pk == input.consol_pk);
//                 if (entity == null)
//                     throw new AppException(L("RecordNotFound"));

//                 // 检查是否已被其他 Consol 占用
//                 var attachedToOther = await _conShipRepository
//                     .GetAll()
//                     .Where(x =>
//                         input.shipment_pks.Contains(x.csl_shipment)
//                         && x.csl_consol != entity.pk)
//                     .Select(x => x.csl_shipment)
//                     .ToListAsync();
//                 if (attachedToOther.Any())
//                 {
//                     throw new AppException(
//                         $"Shipment already attached to other Consol: {string.Join(",", attachedToOther)}");
//                 }

//                 // 查出已挂载到当前 Consol 的，避免重复
//                 var alreadyAttached = await _conShipRepository
//                     .GetAll()
//                     .Where(x =>
//                         x.csl_consol == entity.pk
//                         && input.shipment_pks.Contains(x.csl_shipment))
//                     .Select(x => x.csl_shipment)
//                     .ToListAsync();

//                 var toAttach = input.shipment_pks
//                     .Where(pk => !alreadyAttached.Contains(pk))
//                     .ToList();

//                 foreach (var shipmentPk in toAttach)
//                 {
//                     // 创建中间表关联
//                     await _conShipRepository.InsertAsync(new CSL_CON_SHIP
//                     {
//                         pk = Guid.NewGuid().ToString(),
//                         csl_consol = entity.pk,
//                         csl_shipment = shipmentPk
//                     });
//                 }

//                 // 重新汇总
//                 await RecalculateConsolTotals(entity);

//                 await _conConsolRepository.UpdateAsync(entity);
//                 await unitOfWork.CompleteAsync();

//                 return await GetById(entity.Id);
//             }
//         }

//         /// <summary>
//         /// 解绑子表（从 Consol 移除 Shipment）
//         /// </summary>
//         public async Task<ConConsolQueryDtoOutput> DetachShipments(ConConsolShipmentInput input)
//         {
//             using (var unitOfWork = UnitOfWorkManager.Begin())
//             {
//                 var entity = await _conConsolRepository
//                     .FirstOrDefaultAsync(x => x.pk == input.consol_pk);
//                 if (entity == null)
//                     throw new AppException(L("RecordNotFound"));

//                 // 删除关联记录
//                 await _conShipRepository.DeleteAsync(x =>
//                     x.csl_consol == entity.pk
//                     && input.shipment_pks.Contains(x.csl_shipment));

//                 // 重新汇总
//                 await RecalculateConsolTotals(entity);

//                 await _conConsolRepository.UpdateAsync(entity);
//                 await unitOfWork.CompleteAsync();

//                 return await GetById(entity.Id);
//             }
//         }

//         /// <summary>
//         /// 重新计算 Consol 汇总字段
//         /// </summary>
//         private async Task RecalculateConsolTotals(CON_CONSOL entity)
//         {
//             var conShips = await _conShipRepository
//                 .GetAllListAsync(x => x.csl_consol == entity.pk);

//             var shipmentPks = conShips.Select(x => x.csl_shipment).ToList();

//             if (shipmentPks.Any())
//             {
//                 var shipments = await _shipmentRepository
//                     .GetAll()
//                     .Where(x => shipmentPks.Contains(x.pk))
//                     .ToListAsync();

//                 entity.con_total_shipmentcount = shipments.Count;
//                 entity.con_total_gw = shipments.Sum(x => x.shp_actual_weight ?? 0);
//                 entity.con_total_cbm = shipments.Sum(x => x.shp_actual_volume ?? 0);
//                 entity.con_total_packs = shipments.Sum(x => x.shp_total_package_count ?? 0);
//                 entity.con_consol_chargeable = Math.Max(
//                     entity.con_total_gw ?? 0,
//                     entity.con_total_cbm ?? 0);
//             }
//             else
//             {
//                 entity.con_total_shipmentcount = 0;
//                 entity.con_total_gw = 0;
//                 entity.con_total_cbm = 0;
//                 entity.con_total_packs = 0;
//                 entity.con_consol_chargeable = 0;
//             }
//         }

//         private ADD_JOB_ADDRESS CreateAddress(
//             AddJobAddressCreateUpdateDtoInput input,
//             string parentId,
//             string addressType)
//         {
//             var address = ObjectMapper.Map<ADD_JOB_ADDRESS>(input);
//             address.pk = Guid.NewGuid().ToString();
//             address.add_parent_id = parentId;
//             address.add_parent_table_code = "CON";
//             address.add_address_type = addressType;
//             address.add_is_active = 1;
//             address.add_country_code = NormalizeInput(input.add_country_code)?.ToUpperInvariant();
//             return address;
//         }

//         /// <summary>
//         /// 构建 WHERE 子句
//         /// </summary>
//         private static string TblBuildWhere(List<SjcEBooking.Application.Common.Dto.QueryFilterDto> filters, Dapper.DynamicParameters dp)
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
//                     if (!long.TryParse(item.val, out var _))
//                     {
//                         throw new AppException("input parmas incorrect.");
//                     }
//                 }
//                 if (item.op == "between")
//                 {
//                     if (!string.IsNullOrWhiteSpace(item.start))
//                     {
//                         var paramNameStart = $"@p{dp.ParameterNames.Count()}";
//                         parts.Add($" AND t.{item.key} >= {paramNameStart} ");
//                         dp.Add(paramNameStart, item.start);
//                     }
//                     if (!string.IsNullOrWhiteSpace(item.end))
//                     {
//                         var paramNameEnd = $"@p{dp.ParameterNames.Count()}";
//                         parts.Add($" AND t.{item.key} <= {paramNameEnd}");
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

//             return string.Join("", parts);
//         }

//         /// <summary>
//         /// 导出 Consol 列表为 Excel
//         /// </summary>
//         public async Task<byte[]> Export(ConConsolQueryInput input)
//         {
//             input ??= new ConConsolQueryInput();

//             var dp = new Dapper.DynamicParameters();
//             var whereIf = string.Empty;
//             whereIf += TblBuildWhere(input.filters, dp);

//             var sql = @$"
// SELECT t.*
// FROM con_consol t
// where 1 = 1
//     AND t.con_is_cancelled = 0
//     {whereIf}
// ";

//             var orderBy = @"ORDER BY t.id desc";

//             var pageSql = @$"
// {sql}
// {orderBy}
// OFFSET {input.SkipCount} ROWS FETCH NEXT {input.MaxResultCount} ROWS ONLY
// ";

//             var list = await _appSqlServerRepository.QueryAsync<ConConsolDtoOutput>(pageSql, dp);

//             using (var package = new OfficeOpenXml.ExcelPackage())
//             {
//                 var worksheet = package.Workbook.Worksheets.Add("Consols");

//                 // Add header row
//                 worksheet.Cells[1, 1].Value = "Consol No";
//                 worksheet.Cells[1, 2].Value = "Master Bill No";
//                 worksheet.Cells[1, 3].Value = "Transport Mode";
//                 worksheet.Cells[1, 4].Value = "Consol Mode";
//                 worksheet.Cells[1, 5].Value = "Load Port";
//                 worksheet.Cells[1, 6].Value = "Discharge Port";
//                 worksheet.Cells[1, 7].Value = "ETD";
//                 worksheet.Cells[1, 8].Value = "ETA";
//                 worksheet.Cells[1, 9].Value = "Total Shipments";
//                 worksheet.Cells[1, 10].Value = "Total GW";
//                 worksheet.Cells[1, 11].Value = "Total CBM";
//                 worksheet.Cells[1, 12].Value = "Total Packs";
//                 worksheet.Cells[1, 13].Value = "Chargeable Weight";

//                 // Add data rows
//                 var items = list.ToList();
//                 for (int i = 0; i < items.Count; i++)
//                 {
//                     var item = items[i];
//                     worksheet.Cells[i + 2, 1].Value = item.con_unique_consign_ref;
//                     worksheet.Cells[i + 2, 2].Value = item.con_master_bill_num;
//                     worksheet.Cells[i + 2, 3].Value = item.con_transport_mode;
//                     worksheet.Cells[i + 2, 4].Value = item.con_consol_mode;
//                     worksheet.Cells[i + 2, 5].Value = item.con_load_port;
//                     worksheet.Cells[i + 2, 6].Value = item.con_discharge_port;
//                     worksheet.Cells[i + 2, 7].Value = item.con_etd;
//                     worksheet.Cells[i + 2, 8].Value = item.con_eta;
//                     worksheet.Cells[i + 2, 9].Value = item.con_total_shipmentcount;
//                     worksheet.Cells[i + 2, 10].Value = item.con_total_gw;
//                     worksheet.Cells[i + 2, 11].Value = item.con_total_cbm;
//                     worksheet.Cells[i + 2, 12].Value = item.con_total_packs;
//                     worksheet.Cells[i + 2, 13].Value = item.con_consol_chargeable;
//                 }

//                 // Auto fit columns
//                 worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

//                 return package.GetAsByteArray();
//             }
//         }
//     }
// }