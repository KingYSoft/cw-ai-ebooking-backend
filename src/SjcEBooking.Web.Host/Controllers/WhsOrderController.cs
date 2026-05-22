// using Abp.Application.Services.Dto;
// using Abp.IO.Extensions;
// using Facade;
// using Facade.AspNetCore.Mvc.Authorization;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Consol;
// using SjcEBooking.Application.EditLock;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Shipment;
// using SjcEBooking.Application.Shipment.Dto;
// using SjcEBooking.Application.WhsOrder;
// using SjcEBooking.Application.WhsOrder.Dto;
// using SjcEBooking.SqlServer.EntityFrameworkCore;
// using SjcEBooking.Web.Core.Controllers;
// using System;
// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     [Route("whs-order")]
//     public class WhsOrderController : SjcEBookingControllerBase
//     {
//         private readonly IWhsOrderApplication _iWhsOrderApplication;


//         public WhsOrderController(IWhsOrderApplication iWhsOrderApplication)
//         {
//             _iWhsOrderApplication = iWhsOrderApplication;
//         }

//         [HttpGet]
//         [Route("page-whs-order")]
//         public async Task<JsonResponse<PagedResultDto<WhsOrderDtoOutput>>> PageWhsOrder([FromQuery] WhsOrderQueryInput input)
//         {
//             var whsOrderList = await _iWhsOrderApplication.PageWhsOrder(input);
//             return new JsonResponse<PagedResultDto<WhsOrderDtoOutput>>
//             {
//                 Data = whsOrderList
//             };
//         }
//         [HttpGet]
//         [Route("whs-order-getbyid")]
//         public async Task<JsonResponse<WhsOrderByQueryOutput>> GetById([Required] string pkid)
//         {

//             var data = await _iWhsOrderApplication.GetByIdAsync(pkid);
//             return new JsonResponse<WhsOrderByQueryOutput>
//             {
//                 Data = data
//             };
//         }

//         [HttpPost]
//         [Route("save")]
//         public async Task<JsonResponse<WhsOrderSaveOutput>> Save([Required][FromBody] WhsOrderSaveInput input)
//         {
//             var data = await _iWhsOrderApplication.Save(input);
//             return new JsonResponse<WhsOrderSaveOutput>
//             {
//                 Data = data
//             };
//         }




//     }
// }
