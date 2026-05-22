// using System.Collections.Generic;
// using SjcEBooking.Application.Organization;
// using SjcEBooking.Application.Organization.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using Facade.Core.Web;
// using Facade.AspNetCore.Mvc.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Authorization;
// using System.Threading.Tasks;
// using System.ComponentModel.DataAnnotations;
// using Abp.Application.Services.Dto;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     /// <summary>
//     /// 组织前端控制器
//     /// </summary>
//     [Route("api/organization")]
//     [AllowAnonymous]
//     [NoToken]
//     public class OrganizationController : SjcEBookingControllerBase
//     {
//         private readonly IOrganizationApplication _organizationApplication;

//         public OrganizationController(IOrganizationApplication organizationApplication)
//         {
//             _organizationApplication = organizationApplication;
//         }

//         /// <summary>
//         /// 分页查询 Organization 列表
//         /// </summary>
//         [HttpGet]
//         [Route("query-page")]
//         [AllowAnonymous]
//         public async Task<JsonResponse<PagedResultDto<OrgListDtoOutput>>> QueryPage([FromQuery] OrgQueryInput input)
//         {
//             var data = await _organizationApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<OrgListDtoOutput>>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 根据 ID 获取 Organization 详情（含子表）
//         /// </summary>
//         [HttpGet]
//         [Route("get/{id}")]
//         public async Task<JsonResponse<OrgQueryDetailOutput>> GetById([Required] string id)
//         {
//             var data = await _organizationApplication.GetById(long.Parse(id));
//             return new JsonResponse<OrgQueryDetailOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 创建或修改 Organization（主表 + 子表一起提交）
//         /// </summary>
//         [HttpPost]
//         [Route("create-or-update")]
//         public async Task<JsonResponse<OrgCreateOrUpdateOutput>> CreateOrUpdate([FromBody] OrgCreateOrUpdateInput input)
//         {
//             var data = await _organizationApplication.CreateOrUpdate(input);
//             return new JsonResponse<OrgCreateOrUpdateOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 删除 Organization（根据系统 ID）
//         /// </summary>
//         [HttpDelete]
//         [Route("delete/{id}")]
//         public async Task<JsonResponse> Delete([Required] string id)
//         {
//             await _organizationApplication.Delete(long.Parse(id));
//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 根据条件查询 Organization 列表（用于前端表格）
//         /// </summary>
//         [HttpPost]
//         [Route("tbl")]
//         public async Task<JsonResponse<PagedResultDto<OrgListDtoOutput>>> Tbl([FromBody] OrgQueryInput input)
//         {
//             var data = await _organizationApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<OrgListDtoOutput>>
//             {
//                 Data = data
//             };
//         }
//         [Route("save-org-address")]
//         [HttpPost]
//         public async Task<JsonResponse<OrganizationSaveOrgAddressOutput>> SaveOrgAddress([Required][FromBody] OrganizationSaveOrgAddressInput input)
//         {
//             return new JsonResponse<OrganizationSaveOrgAddressOutput>
//             {
//                 Data = await _organizationApplication.SaveOrgAddress(input)
//             };
//         }
//         [Route("query-org-address")]
//         [HttpGet]
//         public async Task<JsonResponse<OrganizationQueryOrgAddressOutput>> QueryOrgAddress([FromQuery] OrganizationQueryOrgAddressInput input)
//         {
//             return new JsonResponse<OrganizationQueryOrgAddressOutput>
//             {
//                 Data = await _organizationApplication.QueryOrgAddress(input)
//             };
//         }

//         [Route("query-org-carrier")]
//         [HttpGet]
//         public async Task<JsonResponse<OrganizationQueryCarrierOutput>> QueryCarrier([FromQuery] OrganizationQueryCarrierInput input)
//         {
//             return new JsonResponse<OrganizationQueryCarrierOutput>
//             {
//                 Data = await _organizationApplication.QueryCarrier(input)
//             };
//         }
//     }
// }
