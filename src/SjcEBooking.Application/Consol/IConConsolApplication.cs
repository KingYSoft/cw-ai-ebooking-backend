// using SjcEBooking.Application.Consol.Dto;
// using SjcEBooking.Application.Po.Dto;
// using Abp.Application.Services.Dto;
// using System.Collections.Generic;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Consol
// {
//     /// <summary>
//     /// Consol 应用服务接口
//     /// </summary>
//     public interface IConConsolApplication : ISjcEBookingApplicationBase
//     {
//         /// <summary>
//         /// 分页查询 Consol 列表
//         /// </summary>
//         Task<PagedResultDto<ConConsolDtoOutput>> QueryPage(ConConsolQueryInput input);

//         /// <summary>
//         /// 根据主键获取 Consol
//         /// </summary>
//         Task<ConConsolQueryDtoOutput> GetById(long id);

//         /// <summary>
//         /// 创建 Consol
//         /// </summary>
//         Task<ConConsolDtoOutput> Create(ConConsolCreateInput input);

//         /// <summary>
//         /// 更新 Consol
//         /// </summary>
//         Task<ConConsolDtoOutput> Update(ConConsolUpdateInput input);

//         /// <summary>
//         /// 删除 Consol
//         /// </summary>
//         Task Delete(long id);

//         /// <summary>
//         /// 查询可挂载的 Shipment 列表
//         /// </summary>
//         Task<List<ConShipmentDto>> QueryMatchingShipments(MatchingShipmentQueryInput input);

//         /// <summary>
//         /// 根据业务主键删除 Consol
//         /// </summary>
//         Task DeleteByPk(string pk);

//         /// <summary>
//         /// 绑定子表（挂载 Shipment 到 Consol）
//         /// </summary>
//         Task<ConConsolQueryDtoOutput> AttachShipments(ConConsolShipmentInput input);

//         /// <summary>
//         /// 解绑子表（从 Consol 移除 Shipment）
//         /// </summary>
//         Task<ConConsolQueryDtoOutput> DetachShipments(ConConsolShipmentInput input);

//         /// <summary>
//         /// 根据 Shipment PK 获取关联的 Consol
//         /// </summary>
//         Task<ConConsolDtoOutput> GetByShipmentPk(string shipmentPk);

//         /// <summary>
//         /// 导出 Consol 列表为 Excel
//         /// </summary>
//         Task<byte[]> Export(ConConsolQueryInput input);
//     }
// }