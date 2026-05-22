// using SjcEBooking.Application.Branch;
// using SjcEBooking.Application.Branch.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;
// using Facade.AspNetCore.Mvc.Authorization;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     [Route("branch")]
//     public class BranchController : SjcEBookingControllerBase
//     {
//         private readonly IBranchApplication _branchApplication;

//         public BranchController(IBranchApplication branchApplication)
//         {
//             _branchApplication = branchApplication;
//         }

//         /// <summary>
//         /// 分页查询分公司列表
//         /// </summary>
//         [HttpPost]
//         [Route("query-page")]
//         public async Task<JsonResponse<PagedResultDto<SysBranchDtoOutput>>> QueryPage([FromBody] BranchQueryInput input)
//         {
//             var data = await _branchApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<SysBranchDtoOutput>>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 创建或更新
//         /// </summary>
//         [HttpPost]
//         [Route("save")]
//         public async Task<JsonResponse<SysBranchDtoOutput>> Save([FromBody] SysBranchCreateUpdateDtoInput input)
//         {
//             var data = await _branchApplication.Save(input);
//             return new JsonResponse<SysBranchDtoOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 删除分公司（根据 ID）
//         /// </summary>
//         [Route("delete/{id}")]
//         [HttpPost]
//         public async Task<JsonResponse> Delete([Required] long id)
//         {
//             await _branchApplication.Delete(id);
//             return new JsonResponse();
//         }


//         /// <summary>
//         ///根据Branch_pk or brancj_code 查询 branch信息
//         /// </summary>
//         [HttpPost]
//         [Route("get")]
//         [NoToken]
//         public async Task<JsonResponse<SysBranchDtoOutput>> GetByPk([FromBody] GetBranchInput input )
//         {
//             var data = await _branchApplication.GetByPk(input);
//             return new JsonResponse<SysBranchDtoOutput>
//             {
//                 Data = data
//             };
//         }
//     }
// }
