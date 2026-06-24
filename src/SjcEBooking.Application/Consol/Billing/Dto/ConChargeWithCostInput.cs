// using System.Collections.Generic;
// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.Consol.Billing.Dto
// {
//     /// <summary>
//     /// 主表 charge 携带子表 cost_items 的入参 (用于 CreateOrUpdate 增量保存)
//     /// </summary>
//     public class ConChargeWithCostInput : JchConChargeCreateUpdateDtoInput
//     {
//         /// <summary>
//         /// 子表: 按 shipment 分摊的明细
//         /// - 带 pk 修改, 不带 pk 新增, 数据库中有但前端没传的逻辑删除 (作废)
//         /// </summary>
//         public List<ConCostCreateUpdateDtoInput> cost_items { get; set; }
//     }
// }
