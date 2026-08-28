// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Routing.Dto;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using Abp.Application.Services.Dto;
// using Facade;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.EntityFrameworkCore;

// namespace SjcEBooking.Application.Routing
// {
//     /// <summary>
//     /// Routing 应用服务实现
//     /// </summary>
//     public class RoutingApplication : SjcEBookingApplicationBase, IRoutingApplication
//     {
//         private readonly IRoutingRepository _routingRepository;
//         private readonly ICslConShipRepository _conShipRepository;

//         public RoutingApplication(
//             IRoutingRepository routingRepository,
//             ICslConShipRepository conShipRepository)
//         {
//             _routingRepository = routingRepository;
//             _conShipRepository = conShipRepository;
//         }

//         /// <summary>
//         /// 分页查询 Routing 列表
//         /// </summary>
//         public async Task<PagedResultDto<RoutingDtoOutput>> QueryPage(RoutingQueryInput input)
//         {
//             input ??= new RoutingQueryInput();

//             var query = _routingRepository.GetAll();

//             // 如果传入了 bl_pk 和 parent_type，根据类型进行不同查询逻辑
//             if (!string.IsNullOrWhiteSpace(input.bl_pk) && !string.IsNullOrWhiteSpace(input.parent_type))
//             {
//                 if (input.parent_type == "CON")
//                 {
//                     // CON 类型：直接使用 bl_pk 作为 con_pk 查询
//                     query = query.Where(x => x.routing_parent_pk == input.bl_pk);
//                 }
//                 else if (input.parent_type == "SHP")
//                 {
//                     // SHP 类型：通过中间表查询关联的 con_pk 列表
//                     var conPks = await _conShipRepository
//                         .GetAll()
//                         .Where(x => x.csl_shipment == input.bl_pk)
//                         .Select(x => x.csl_consol)
//                         .ToListAsync();

//                     // 如果没有关联的 con，直接返回空
//                     if (!conPks.Any())
//                     {
//                         return new PagedResultDto<RoutingDtoOutput>
//                         {
//                             TotalCount = 0,
//                             Items = new List<RoutingDtoOutput>()
//                         };
//                     }

//                     // 用 con_pk 列表查询 Routing
//                     query = query.Where(x => conPks.Contains(x.routing_parent_pk));
//                 }
//             }

//             // 根据 parent_type 过滤
//             if (!string.IsNullOrWhiteSpace(input.parent_type))
//             {
//                 query = query.Where(x => x.routing_parent_type == input.parent_type);
//             }

//             var totalCount = await query.CountAsync();

//             query = query.OrderByDescending(x => x.Id);

//             var items = query
//                 .Skip(input.SkipCount)
//                 .Take(input.MaxResultCount)
//                 .ToList();

//             var dtos = items.Select(x => ObjectMapper.Map<RoutingDtoOutput>(x)).ToList();

//             return new PagedResultDto<RoutingDtoOutput>
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         /// <summary>
//         /// 根据系统主键获取 Routing
//         /// </summary>
//         public async Task<RoutingDtoOutput> GetById(long id)
//         {
//             var entity = await _routingRepository.FirstOrDefaultAsync(x => x.Id == id);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             return ObjectMapper.Map<RoutingDtoOutput>(entity);
//         }

//         /// <summary>
//         /// 根据业务主键获取 Routing
//         /// </summary>
//         public async Task<RoutingDtoOutput> GetByPk(string pk)
//         {
//             var entity = await _routingRepository.FirstOrDefaultAsync(x => x.pk == pk);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             return ObjectMapper.Map<RoutingDtoOutput>(entity);
//         }

//         /// <summary>
//         /// 创建 Routing
//         /// </summary>
//         public async Task<RoutingDtoOutput> Create(RoutingCreateInput input)
//         {
//             // 检查 pk 是否已存在
//             var existing = await _routingRepository.FirstOrDefaultAsync(x => x.pk == input.pk);
//             if (existing != null)
//             {
//                 throw new AppException("Routing PK already exists");
//             }

//             // 根据 parent_type 处理 parent_pk
//             string actualParentPk = input.routing_parent_pk;

//             if (input.routing_parent_type == "SHP")
//             {
//                 // SHP 类型：通过中间表查询关联的 con_pk
//                 var conPks = await _conShipRepository
//                     .GetAll()
//                     .Where(x => x.csl_shipment == input.routing_parent_pk)
//                     .Select(x => x.csl_consol)
//                     .ToListAsync();

//                 if (!conPks.Any())
//                 {
//                     throw new AppException($"No CON found for shipment: {input.routing_parent_pk}");
//                 }

//                 // 使用第一个关联的 con_pk
//                 actualParentPk = conPks.First();
//             }

//             var entity = new ROUTING
//             {
//                 pk = input.pk,
//                 routing_is_active = input.routing_is_active,
//                 routing_transport_mode = input.routing_transport_mode,
//                 routing_leg_order = input.routing_leg_order,
//                 routing_transport_type = input.routing_transport_type,
//                 routing_status = input.routing_status,
//                 routing_vessel = input.routing_vessel,
//                 routing_voyage_flight = input.routing_voyage_flight,
//                 routing_load_port = input.routing_load_port,
//                 routing_discharge_port = input.routing_discharge_port,
//                 routing_etd = input.routing_etd,
//                 routing_atd = input.routing_atd,
//                 routing_eta = input.routing_eta,
//                 routing_ata = input.routing_ata,
//                 routing_carrier = input.routing_carrier,
//                 routing_parent_type = input.routing_parent_type,
//                 routing_parent_pk = actualParentPk
//             };

//             await _routingRepository.InsertAsync(entity);
//             CurrentUnitOfWork.SaveChanges();

//             return ObjectMapper.Map<RoutingDtoOutput>(entity);
//         }

//         /// <summary>
//         /// 更新 Routing
//         /// </summary>
//         public async Task<RoutingDtoOutput> Update(RoutingUpdateInput input)
//         {
//             var entity = await _routingRepository.FirstOrDefaultAsync(x => x.Id == input.Id);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             entity.routing_is_active = input.routing_is_active;
//             entity.routing_transport_mode = input.routing_transport_mode;
//             entity.routing_leg_order = input.routing_leg_order;
//             entity.routing_transport_type = input.routing_transport_type;
//             entity.routing_status = input.routing_status;
//             entity.routing_vessel = input.routing_vessel;
//             entity.routing_voyage_flight = input.routing_voyage_flight;
//             entity.routing_load_port = input.routing_load_port;
//             entity.routing_discharge_port = input.routing_discharge_port;
//             entity.routing_etd = input.routing_etd;
//             entity.routing_atd = input.routing_atd;
//             entity.routing_eta = input.routing_eta;
//             entity.routing_ata = input.routing_ata;
//             entity.routing_carrier = input.routing_carrier;

//             await _routingRepository.UpdateAsync(entity);
//             CurrentUnitOfWork.SaveChanges();

//             return ObjectMapper.Map<RoutingDtoOutput>(entity);
//         }

//         /// <summary>
//         /// 删除 Routing（根据系统 ID）
//         /// </summary>
//         public async Task Delete(long id)
//         {
//             await _routingRepository.DeleteAsync(x => x.Id == id);
//         }

//         /// <summary>
//         /// 根据业务主键删除 Routing
//         /// </summary>
//         public async Task DeleteByPk(string pk)
//         {
//             await _routingRepository.DeleteAsync(x => x.pk == pk);
//         }

//         public async Task Save(RoutingSaveInput input)
//         {
//             input ??= new RoutingSaveInput();
//             input.list ??= new List<RoutingCreateUpdateDtoInput>();
//             if (string.IsNullOrWhiteSpace(input.consol_pk))
//             {
//                 return;
//             }

//             await _routingRepository.DeleteAsync(a => a.routing_parent_pk == input.consol_pk
//                 && a.routing_parent_type == "CON");

//             var i = 0;
//             foreach (var ll in input.list)
//             {
//                 i++;
//                 var eee = ObjectMapper.Map<ROUTING>(ll);
//                 eee.Id = 0;
//                 eee.routing_leg_order = i;
//                 eee.pk = null;
//                 eee.routing_parent_pk = input.consol_pk;
//                 eee.routing_parent_type = "CON";
//                 eee.routing_is_active = 1;
//                 eee.Id = await _routingRepository.InsertAndGetIdAsync(eee);
//             }
//         }
//     }
// }
