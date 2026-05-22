// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.PoManagement;
// using SjcEBooking.Application.PoManagement.Dto;
// using SjcEBooking.Web.Core.Controllers;

// namespace SjcEBooking.Web.Host.Controllers;

// /// <summary>
// /// 订单主表前端控制器
// /// </summary>
// [Route("api/po-head")]
// public class PoHeadController : SjcEBookingControllerBase
// {
//     private readonly IPoManagementApplication _poManagementApplication;

//     public PoHeadController(IPoManagementApplication poManagementApplication)
//     {
//         _poManagementApplication = poManagementApplication;
//     }

//     /// <summary>
//     /// 根据订单号 查询主表详情
//     /// </summary>
//     /// <returns></returns>
//     [HttpGet]
//     [Route("get/{number}")]
//     public async Task<JsonResponse<PoHeadDtoOutput>> GetByPoNumber([Required] string number)
//     {
//         var result = await _poManagementApplication.GetByPoNumber(number);
//         return new JsonResponse<PoHeadDtoOutput>(result);
//     }

//     /// <summary>
//     /// 分页查询商品行
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     [HttpPost]
//     [Route("pagePoLine")]
//     public async Task<PagedResultDto<PoLineDtoOutput>> pagePoLine([FromBody] PoLinePageQueryInput input)
//     {
//         return await _poManagementApplication.PagePoLine(input);
//     }

//     /// <summary>
//     /// 查询商品行详情（包含子行列表）
//     /// </summary>
//     /// <param name="poLinePk">商品行主键</param>
//     /// <returns></returns>
//     [HttpGet]
//     [Route("getPoLineDetail/{poLinePk}")]
//     public async Task<JsonResponse<PoLineDetailOutput>> GetPoLineDetail([Required] string poLinePk)
//     {
//         var result = await _poManagementApplication.GetPoLineDetail(poLinePk);
//         return new JsonResponse<PoLineDetailOutput>(result);
//     }
// }