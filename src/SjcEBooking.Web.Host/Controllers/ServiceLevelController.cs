// using SjcEBooking.Application.ServiceLevel;
// using SjcEBooking.Application.ServiceLevel.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using System.Collections.Generic;
// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     [Route("service-level")]
//     public class ServiceLevelController : SjcEBookingControllerBase
//     {
//         private readonly IServiceLevelApplication _serviceLevelApplication;

//         public ServiceLevelController(IServiceLevelApplication serviceLevelApplication)
//         {
//             _serviceLevelApplication = serviceLevelApplication;
//         }

//         [HttpGet]
//         [Route("query-page")]
//         public async Task<JsonResponse<PagedResultDto<ServiceLevelDtoOutput>>> QueryPage([FromQuery] ServiceLevelQueryInput input)
//         {
//             var data = await _serviceLevelApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<ServiceLevelDtoOutput>>
//             {
//                 Data = data
//             };
//         }

//         [HttpPost]
//         [Route("save")]
//         public async Task<JsonResponse<ServiceLevelDtoOutput>> Save([FromBody] ServiceLevelCreateUpdateDtoInput input)
//         {
//             var data = await _serviceLevelApplication.Save(input);
//             return new JsonResponse<ServiceLevelDtoOutput>
//             {
//                 Data = data
//             };
//         }

//         [HttpPost]
//         [Route("delete/{id}")]
//         public async Task<JsonResponse> Delete([Required] long id)
//         {
//             await _serviceLevelApplication.Delete(id);
//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 前端下拉框
//         /// </summary>
//         /// <param name="query"></param>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("options")]
//         public async Task<JsonResponse<List<ServiceLevelOptionOutput>>> Options([FromQuery] string query)
//         {
//             var data = await _serviceLevelApplication.Options(query);
//             return new JsonResponse<List<ServiceLevelOptionOutput>>
//             {
//                 Data = data
//             };
//         }
//     }
// }
