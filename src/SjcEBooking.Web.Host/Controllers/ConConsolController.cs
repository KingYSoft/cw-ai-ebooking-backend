// using SjcEBooking.Application.Consol;
// using SjcEBooking.Application.Consol.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using System.ComponentModel.DataAnnotations;
// using Abp.Application.Services.Dto;
// using SjcEBooking.Application.EditLock;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     /// <summary>
//     /// Consol 管理控制器
//     /// </summary>
//     [Route("api/con-consol")]
//     public class ConConsolController : SjcEBookingControllerBase
//     {
//         private readonly IConConsolApplication _conConsolApplication;
//         private readonly IEditLockApplication _editLockApplication;

//         public ConConsolController(
//             IConConsolApplication conConsolApplication,
//             IEditLockApplication editLockApplication)
//         {
//             _conConsolApplication = conConsolApplication;
//             _editLockApplication = editLockApplication;
//         }

//         /// <summary>
//         /// 分页查询 Consol 列表
//         /// </summary>
//         [Route("query-page")]
//         [HttpPost]
//         public async Task<JsonResponse<PagedResultDto<ConConsolDtoOutput>>> QueryPage([Required][FromBody] ConConsolQueryInput input)
//         {
//             var data = await _conConsolApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<ConConsolDtoOutput>>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 根据 ID 获取 Consol 详情
//         /// </summary>
//         [HttpGet]
//         [Route("get/{id}")]
//         public async Task<JsonResponse<ConConsolQueryDtoOutput>> GetById([Required] string id)
//         {
//             var data = await _conConsolApplication.GetById(long.Parse(id));
//             return new JsonResponse<ConConsolQueryDtoOutput>
//             {
//                 Data = data
//             };
//         }


//         /// <summary>
//         /// 根据 Shipment PK 获取关联的 Consol
//         /// </summary>
//         [HttpGet]
//         [Route("get-by-shipment-pk/{shipmentPk}")]
//         public async Task<JsonResponse<ConConsolDtoOutput>> GetByShipmentPk([Required] string shipmentPk)
//         {
//             var data = await _conConsolApplication.GetByShipmentPk(shipmentPk);
//             return new JsonResponse<ConConsolDtoOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 创建 Consol
//         /// </summary>
//         [HttpPost]
//         [Route("create")]
//         public async Task<JsonResponse<ConConsolDtoOutput>> Create([FromBody] ConConsolCreateInput input)
//         {
//             var data = await _conConsolApplication.Create(input);
//             return new JsonResponse<ConConsolDtoOutput>
//             {
//                 Data = data
//             };
//         }


//         /// <summary>
//         /// 查询可挂载的 Shipment 列表
//         /// </summary>
//         [HttpPost]
//         [Route("matching-shipments")]
//         public async Task<JsonResponse<List<ConShipmentDto>>> QueryMatchingShipments([FromBody] MatchingShipmentQueryInput input)
//         {
//             var data = await _conConsolApplication.QueryMatchingShipments(input);
//             return new JsonResponse<List<ConShipmentDto>>
//             {
//                 Data = data
//             };
//         }


//         /// <summary>
//         /// 绑定子表（挂载 Shipment 到 Consol，支持多个）
//         /// </summary>
//         [HttpPost]
//         [Route("attach-shipments")]
//         public async Task<JsonResponse<ConConsolQueryDtoOutput>> AttachShipments([FromBody] ConConsolShipmentInput input)
//         {
//             await _editLockApplication.ValidateCanSave("consolidation", input?.consol_pk);
//             var data = await _conConsolApplication.AttachShipments(input);
//             return new JsonResponse<ConConsolQueryDtoOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 解绑子表（从 Consol 移除 Shipment，支持多个）
//         /// </summary>
//         [HttpPost]
//         [Route("detach-shipments")]
//         public async Task<JsonResponse<ConConsolQueryDtoOutput>> DetachShipments([FromBody] ConConsolShipmentInput input)
//         {
//             await _editLockApplication.ValidateCanSave("consolidation", input?.consol_pk);
//             var data = await _conConsolApplication.DetachShipments(input);
//             return new JsonResponse<ConConsolQueryDtoOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 更新 Consol
//         /// </summary>
//         [HttpPut]
//         [Route("update")]
//         public async Task<JsonResponse<ConConsolDtoOutput>> Update([FromBody] ConConsolUpdateInput input)
//         {
//             await _editLockApplication.ValidateCanSave("consolidation", input?.pk);
//             var data = await _conConsolApplication.Update(input);
//             return new JsonResponse<ConConsolDtoOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 删除 Consol（根据系统 ID）
//         /// </summary>
//         [HttpDelete]
//         [Route("delete/{id}")]
//         public async Task<JsonResponse> Delete([Required] string id)
//         {
//             await _conConsolApplication.Delete(long.Parse(id));
//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 导出 Consol 列表为 Excel
//         /// </summary>
//         [HttpPost]
//         [Route("export")]
//         public async Task<IActionResult> Export([Required][FromBody] ConConsolQueryInput input)
//         {
//             var excelBytes = await _conConsolApplication.Export(input);
//             return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Consols.xlsx");
//         }

//     }
// }
