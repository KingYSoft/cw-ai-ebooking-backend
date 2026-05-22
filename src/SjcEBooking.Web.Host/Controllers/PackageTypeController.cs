// using SjcEBooking.Application.PackageType;
// using SjcEBooking.Application.PackageType.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     [Route("package-type")]
//     public class PackageTypeController : SjcEBookingControllerBase
//     {
//         private readonly IPackageTypeApplication _packageTypeApplication;

//         public PackageTypeController(IPackageTypeApplication packageTypeApplication)
//         {
//             _packageTypeApplication = packageTypeApplication;
//         }

//         [HttpGet]
//         [Route("query-page")]
//         public async Task<JsonResponse<PagedResultDto<PackageTypeDtoOutput>>> QueryPage([FromQuery] PackageTypeQueryInput input)
//         {
//             var data = await _packageTypeApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<PackageTypeDtoOutput>>
//             {
//                 Data = data
//             };
//         }

//         [HttpPost]
//         [Route("save")]
//         public async Task<JsonResponse<PackageTypeDtoOutput>> Save([FromBody] PackageTypeCreateUpdateDtoInput input)
//         {
//             var data = await _packageTypeApplication.Save(input);
//             return new JsonResponse<PackageTypeDtoOutput>
//             {
//                 Data = data
//             };
//         }

//         [HttpPost]
//         [Route("delete/{id}")]
//         public async Task<JsonResponse> Delete([Required] long id)
//         {
//             await _packageTypeApplication.Delete(id);
//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 查询 package type 业务中使用
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("query-list")]
//         public async Task<JsonResponse<PackageTypeQueryListOutput>> QueryList([FromQuery] PackageTypeQueryListInput input)
//         {
//             return new JsonResponse<PackageTypeQueryListOutput>
//             {
//                 Data = await _packageTypeApplication.QueryList(input)
//             };
//         }
//     }
// }
