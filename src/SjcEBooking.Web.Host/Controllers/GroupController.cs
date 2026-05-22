// using SjcEBooking.Application.Currency;
// using Abp.Application.Services.Dto;
// using Facade.Core.Web;
// using InfinityPortal.Application.Role.Dto;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Group.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using System.Collections.Generic;
// using System.Threading.Tasks;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     /// <summary>
//     /// group controller
//     /// </summary>
//     [Route("group")]
//     public class GroupController : SjcEBookingControllerBase
//     {
//         private readonly IGroupApplication _groupApplication;
//         public GroupController(IGroupApplication groupApplication)
//         {
//             _groupApplication = groupApplication;
//         }

//         [Route("all-permission")]
//         [HttpGet]
//         public async Task<JsonResponse<GroupAllPermissionOutput>> AllPermission()
//         {
//             return new JsonResponse<GroupAllPermissionOutput>()
//             {
//                 Data = await _groupApplication.AllPermission()
//             };
//         }

//         [HttpGet]
//         [Route("query-page")]
//         public async Task<JsonResponse<PagedResultDto<SysGroupDtoOutput>>> QueryPage([FromQuery] GroupQueryInput input)
//         {
//             var data = await _groupApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<SysGroupDtoOutput>>
//             {
//                 Data = data,
//             };
//         }

//         [HttpGet]
//         [Route("detail")]
//         public async Task<JsonResponse<GroupDetailOutput>> Detail([FromQuery] long? id, [FromQuery] string pk)
//         {
//             var data = await _groupApplication.Detail(id, pk);
//             return new JsonResponse<GroupDetailOutput>
//             {
//                 Data = data,
//             };
//         }

//         [HttpPost]
//         [Route("save")]
//         public async Task<JsonResponse<GroupSaveOutput>> Save([FromBody] GroupSaveInput input)
//         {
//             return new JsonResponse<GroupSaveOutput>()
//             {
//                 Data = await _groupApplication.Save(input)
//             };
//         }

//         [HttpGet]
//         [Route("dept-options")]
//         public async Task<JsonResponse<List<GroupDeptOptionOutput>>> DeptOptions([FromQuery] string query)
//         {
//             var data = await _groupApplication.DeptOptions(query);
//             return new JsonResponse<List<GroupDeptOptionOutput>>
//             {
//                 Data = data,
//             };
//         }
//     }
// }
