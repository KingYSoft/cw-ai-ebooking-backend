// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Routing;
// using SjcEBooking.Application.Routing.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;

// namespace SjcEBooking.Web.Host.Controllers;

// /// <summary>
// /// Routing 前端控制器
// /// </summary>
// [Route("api/routing")]
// public class RoutingController : SjcEBookingControllerBase
// {
//     private readonly IRoutingApplication _routingApplication;

//     public RoutingController(IRoutingApplication routingApplication)
//     {
//         _routingApplication = routingApplication;
//     }

//     /// <summary>
//     /// 分页查询 Routing 列表
//     /// </summary>
//     [HttpGet]
//     [Route("query-page")]
//     public async Task<JsonResponse<PagedResultDto<RoutingDtoOutput>>> QueryPage([FromQuery] RoutingQueryInput input)
//     {
//         var data = await _routingApplication.QueryPage(input);
//         return new JsonResponse<PagedResultDto<RoutingDtoOutput>>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 根据 ID 获取 Routing 详情
//     /// </summary>
//     [HttpGet]
//     [Route("get/{id}")]
//     public async Task<JsonResponse<RoutingDtoOutput>> GetById([Required] string id)
//     {
//         var data = await _routingApplication.GetById(long.Parse(id));
//         return new JsonResponse<RoutingDtoOutput>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 根据业务主键获取 Routing
//     /// </summary>
//     [HttpGet]
//     [Route("get-by-pk/{pk}")]
//     public async Task<JsonResponse<RoutingDtoOutput>> GetByPk([Required] string pk)
//     {
//         var data = await _routingApplication.GetByPk(pk);
//         return new JsonResponse<RoutingDtoOutput>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 创建 Routing
//     /// </summary>
//     [HttpPost]
//     [Route("create")]
//     public async Task<JsonResponse<RoutingDtoOutput>> Create([FromBody] RoutingCreateInput input)
//     {
//         var data = await _routingApplication.Create(input);
//         return new JsonResponse<RoutingDtoOutput>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 更新 Routing
//     /// </summary>
//     [HttpPut]
//     [Route("update")]
//     public async Task<JsonResponse<RoutingDtoOutput>> Update([FromBody] RoutingUpdateInput input)
//     {
//         var data = await _routingApplication.Update(input);
//         return new JsonResponse<RoutingDtoOutput>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 删除 Routing（根据系统 ID）
//     /// </summary>
//     [HttpDelete]
//     [Route("delete/{id}")]
//     public async Task<JsonResponse> Delete([Required] string id)
//     {
//         await _routingApplication.Delete(long.Parse(id));
//         return new JsonResponse();
//     }

//     /// <summary>
//     /// 删除 Routing（根据业务主键）
//     /// </summary>
//     [HttpDelete]
//     [Route("delete-by-pk/{pk}")]
//     public async Task<JsonResponse> DeleteByPk([Required] string pk)
//     {
//         await _routingApplication.DeleteByPk(pk);
//         return new JsonResponse();
//     }

//     /// <summary>
//     /// 创建 Routing
//     /// </summary>
//     [HttpPost]
//     [Route("save")]
//     public async Task<JsonResponse> Save([Required][FromBody] RoutingSaveInput input)
//     {
//         await _routingApplication.Save(input);
//         return new JsonResponse();
//     }
// }