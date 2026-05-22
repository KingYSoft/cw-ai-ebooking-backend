// using SjcEBooking.Application.Company;
// using SjcEBooking.Application.Company.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using System.Collections.Generic;
// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;
// using Facade.AspNetCore.Mvc.Authorization;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     [Route("company")]
//     public class CompanyController : SjcEBookingControllerBase
//     {
//         private readonly ICompanyApplication _companyApplication;

//         public CompanyController(ICompanyApplication companyApplication)
//         {
//             _companyApplication = companyApplication;
//         }

//         /// <summary>
//         /// 分页查询公司列表
//         /// </summary>
//         [HttpPost]
//         [Route("query-page")]
//         public async Task<JsonResponse<PagedResultDto<SysCompanyDtoOutput>>> QueryPage([FromBody] CompanyQueryInput input)
//         {
//             var data = await _companyApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<SysCompanyDtoOutput>>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 创建或更新
//         /// </summary>
//         [HttpPost]
//         [Route("save")]
//         public async Task<JsonResponse<SysCompanyDtoOutput>> Save([FromBody] SysCompanyCreateUpdateDtoInput input)
//         {
//             var data = await _companyApplication.Save(input);
//             return new JsonResponse<SysCompanyDtoOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 删除公司（根据 ID）
//         /// </summary>
//         [Route("delete/{id}")]
//         [HttpPost]
//         public async Task<JsonResponse> Delete([Required] long id)
//         {
//             await _companyApplication.Delete(id);
//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 查询exrate_sell_rate
//         /// </summary>
//         [HttpPost]
//         [Route("get")]
//         public async Task<JsonResponse<List<CompanyQueryRateOutput>>> Get([FromBody] GetCompanyInput input)
//         {
//             var data = await _companyApplication.Get(input);
//             return new JsonResponse<List<CompanyQueryRateOutput>>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 查询汇率（exchange_rate is_active=1）
//         /// </summary>
//         [HttpPost]
//         [Route("query-exchange-rate")]
//         public async Task<JsonResponse<List<ExchangeRateDtoOutput>>> QueryExchangeRate([FromBody] ExchangeRateQueryInput input)
//         {
//             var data = await _companyApplication.QueryExchangeRate(input);
//             return new JsonResponse<List<ExchangeRateDtoOutput>>
//             {
//                 Data = data
//             };
//         }
//     }
// }
