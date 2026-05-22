// using SjcEBooking.Application.Currency;
// using SjcEBooking.Application.Currency.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using System;
// using System.Threading.Tasks;
// using System.ComponentModel.DataAnnotations;
// using Abp.Application.Services.Dto;
// using SjcEBooking.Application.Po.Dto;
// using System.Collections.Generic;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     /// <summary>
//     /// 货币管理控制器
//     /// </summary>
//     [Route("api/currency")]
//     public class CurrencyController : SjcEBookingControllerBase
//     {
//         private readonly ICurrencyApplication _currencyApplication;

//         public CurrencyController(ICurrencyApplication currencyApplication)
//         {
//             _currencyApplication = currencyApplication;
//         }

//         /// <summary>
//         /// 分页查询货币列表
//         /// </summary>
//         [HttpGet]
//         [Route("query-page")]
//         public async Task<JsonResponse<PagedResultDto<CurrencyDtoOutput>>> QueryPage([FromQuery] CurrencyQueryInput input)
//         {
//             var data = await _currencyApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<CurrencyDtoOutput>>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 创建货币
//         /// </summary>
//         [HttpPost]
//         [Route("save")]
//         public async Task<JsonResponse<CurrencyDtoOutput>> Save([FromBody] CurrencySaveInput input)
//         {
//             var data = await _currencyApplication.Save(input);
//             return new JsonResponse<CurrencyDtoOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 删除货币（根据系统 ID）
//         /// </summary> 
//         [Route("delete/{id}")]
//         [HttpPost]
//         public async Task<JsonResponse> Delete([Required] long id)
//         {
//             await _currencyApplication.Delete(id);
//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 前端下拉框
//         /// </summary>
//         /// <param name="query"></param>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("options")]
//         public async Task<JsonResponse<List<CurrencyOptionOutput>>> Options([FromQuery] string query)
//         {
//             var data = await _currencyApplication.Options(query);
//             return new JsonResponse<List<CurrencyOptionOutput>>
//             {
//                 Data = data
//             };
//         }

//     }
// }