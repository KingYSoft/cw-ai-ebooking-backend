// using Abp.Application.Services.Dto;
// using Abp.Domain.Entities;
// using Abp.ObjectMapping;
// using Facade;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.Branch.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.PoManagement.Dto;
// using SjcEBooking.Application.Shipment.Dto;
// using SjcEBooking.Application.WhsOrder.Dto;
// using SjcEBooking.Application.WhsOrderItem.Dto;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using SjcEBooking.SqlServer.EntityFrameworkCore.Repositories;
// using System;
// using System.Collections.Generic;
// using System.ComponentModel.DataAnnotations;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.WhsOrder
// {
//     public class WhsOrderApplication : SjcEBookingApplicationBase, IWhsOrderApplication
//     {
//         private readonly IWhsOrderRepository _iwhsOrderRepository;
//         private readonly IWhsOrderItemRepository _iWhsOrderItemRepository;
//         private readonly IObjectMapper _objectMapper;
//         public WhsOrderApplication(
//           IWhsOrderRepository whsOrderRepository, IWhsOrderItemRepository iWhsOrderItemRepository, IObjectMapper objectMapper)
//         {
//             _iwhsOrderRepository = whsOrderRepository;
//             _iWhsOrderItemRepository = iWhsOrderItemRepository;
//             _objectMapper = objectMapper;
//         }
//         /// <summary>
//         /// 列表
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         public async Task<PagedResultDto<WhsOrderDtoOutput>> PageWhsOrder(WhsOrderQueryInput input)
//         {
//             var query = _iwhsOrderRepository.GetAllReadonly()
//          .Where(x => x.wso_is_cancelled == 0);


//             var sortedQuery = query.OrderByDescending(x => x.CreationTime);

//             var totalCount = await sortedQuery.CountAsync();
//             var data = await sortedQuery
//                 .Skip(input.SkipCount)
//                 .Take(input.MaxResultCount)
//                 .ToListAsync();

//             var whsOrder = ObjectMapper.Map<List<WhsOrderDtoOutput>>(data);
//             return new PagedResultDto<WhsOrderDtoOutput>
//             {
//                 TotalCount = totalCount,
//                 Items = whsOrder
//             };
//         }
//         //详情
//         public async Task<WhsOrderByQueryOutput> GetByIdAsync(string pkid)
//         {

//             // 查询主表
//             var main = await _iwhsOrderRepository.GetAll()
//                 .Where(x => x.pk == pkid && x.wso_is_cancelled==0)
//                 .FirstOrDefaultAsync();

//             if (main == null)
//                 throw new AppException(L("NotFound"));

//             // 查询子表
//             var items = await _iWhsOrderItemRepository.GetAllReadonly()
//                 .Where(x => x.woi_parent_id == pkid && x.woi_parent_table == "WSO")
//                 .ToListAsync();
//             var output = new WhsOrderByQueryOutput();
//             _objectMapper.Map(main, output);
//             output.whsOrderItems = ObjectMapper.Map<List<WhsOrderItemDtoOutput>>(items);
//             return output;

//         }

//         /// 新增修改
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         /// <exception cref="AppException"></exception>
//         public async Task<WhsOrderSaveOutput> Save(WhsOrderSaveInput input)
//         {
//             var output = new WhsOrderSaveOutput();
//             input ??= new WhsOrderSaveInput();
//             input.item_list ??= new List<WhsOrderItemCreateUpdateDtoInput>();
//             #region 校验空
//             #endregion
//             if (input.Id > 0)
//             {
//                 // 查主表
//                 var entity = await _iwhsOrderRepository.GetAsync(input.Id);
//                 if (entity == null)
//                     throw new AppException("数据不存在");

//                 // 更新主表
//                 ObjectMapper.Map(input, entity);
//                 await _iwhsOrderRepository.UpdateAsync(entity);

//                 // 删除旧子表
//                 await _iWhsOrderItemRepository.DeleteAsync(x => x.woi_parent_id == entity.pk && x.woi_parent_table == "WSO");

//                 // 新增子表
//                 foreach (var item in input.item_list)
//                 {
//                     var orderItem = ObjectMapper.Map<WHS_ORDER_ITEM>(item);
//                     orderItem.woi_parent_id = entity.pk;
//                     await _iWhsOrderItemRepository.InsertAsync(orderItem);
//                 }
//                 output.Id = entity.Id;
//                 output.pk = entity.pk;
//             }
//             else
//             {

//                 input.Id = 0;
//                 input.pk = null;

//                 var newEntity = ObjectMapper.Map<WHS_ORDER>(input);
//                 newEntity.Id = await _iwhsOrderRepository.InsertAndGetIdAsync(newEntity);
//                 output.Id = newEntity.Id;
//                 output.pk = newEntity.pk;
//             }
//             #region item list
//             await _iWhsOrderItemRepository.DeleteAsync(a => a.woi_parent_id == output.pk && a.woi_parent_table == "WSO");
//             foreach (var item in input.item_list)
//             {
//                 var childEntity = ObjectMapper.Map<WHS_ORDER_ITEM>(item);
//                 childEntity.woi_parent_id = output.pk;    // 绑定主表主键
//                 childEntity.woi_parent_table = "WSO";
//                 await _iWhsOrderItemRepository.InsertAsync(childEntity);
//             }
//             #endregion

//             return output;
//         }

//         /// <summary>
//         /// 删除（根据 ID）
//         /// </summary>
//         public async Task Delete(string pk)
//         {
//             // 1. 查询主表
//             var entity = await _iwhsOrderRepository.FirstOrDefaultAsync(x => x.pk == pk);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             // 2. 主表软删除
//             entity.wso_is_cancelled = 0;
//             await _iwhsOrderRepository.UpdateAsync(entity);

//             var childItems = await _iWhsOrderItemRepository.GetAll()
//                 .Where(x => x.woi_parent_id == pk && x.woi_parent_table == "WSO")
//                 .ToListAsync();

//             await _iWhsOrderItemRepository.DeleteAsync(x => x.woi_parent_id == pk && x.woi_parent_table == "WSO");
//         }
//     }
// }

