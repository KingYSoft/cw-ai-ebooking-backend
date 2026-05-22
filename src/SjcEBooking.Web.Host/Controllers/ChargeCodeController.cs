// using SjcEBooking.Application.ChargeCode;
// using SjcEBooking.Application.ChargeCode.Dto;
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
//     [Route("charge-code")]
//     public class ChargeCodeController : SjcEBookingControllerBase
//     {
//         private readonly IChargeCodeApplication _chargeCodeApplication;

//         public ChargeCodeController(IChargeCodeApplication chargeCodeApplication)
//         {
//             _chargeCodeApplication = chargeCodeApplication;
//         }


//         /// <summary>
//         /// 分页查询
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("query-page")]
//         public async Task<JsonResponse<PagedResultDto<DicChargeCodeDtoOutput>>> QueryPage([FromQuery] ChargeCodeQueryInput input)
//         {
//             var data = await _chargeCodeApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<DicChargeCodeDtoOutput>>
//             {
//                 Data = data
//             };
//         }


//         /// <summary>
//         /// 添加
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         [HttpPost]
//         [Route("save")]
//         public async Task<JsonResponse<DicChargeCodeDtoOutput>> Save([FromBody] ChargeCodeSaveInput input)
//         {
//             var data = await _chargeCodeApplication.Save(input);
//             return new JsonResponse<DicChargeCodeDtoOutput>
//             {
//                 Data = data
//             };
//         }


//         /// <summary>
//         /// 删除
//         /// </summary>
//         /// <param name="pk"></param>
//         /// <returns></returns>
//         [Route("delete/{pk}")]
//         [HttpPost]
//         public async Task<JsonResponse> Delete([Required] string pk)
//         {
//             await _chargeCodeApplication.Delete(pk);
//             return new JsonResponse();
//         }


//         /// <summary>
//         /// 前端下拉框
//         /// </summary>
//         /// <param name="query"></param>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("options")]
//         public async Task<JsonResponse<List<ChargeCodeOptionOutput>>> Options([FromQuery] string query)
//         {
//             var data = await _chargeCodeApplication.Options(query);
//             return new JsonResponse<List<ChargeCodeOptionOutput>>
//             {
//                 Data = data
//             };
//         }
//     }
// }
