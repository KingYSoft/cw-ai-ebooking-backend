// using Facade.AspNetCore.Mvc.Authorization;
// using Facade.Core.Web;
// using SjcEBooking.Web.Core.Controllers;
// using Microsoft.AspNetCore.Mvc;
// using System;
// using System.Threading.Tasks;
// using SjcEBooking.SqlServer.EntityFrameworkCore;
// using SjcEBooking.Application.Booking;
// using SjcEBooking.Application.Booking.Dto;
// using System.ComponentModel.DataAnnotations;
// using Microsoft.AspNetCore.Http;
// using Facade;
// using Abp.IO.Extensions;
// using SjcEBooking.Application.EditLock;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     [Route("booking")]
//     public class BookingController : SjcEBookingControllerBase
//     {
//         private readonly IBookingApplication _bookingApplication;
//         private readonly IEditLockApplication _editLockApplication;

//         public BookingController(IBookingApplication bookingApplication,
//             IEditLockApplication editLockApplication
//          )
//         {
//             _bookingApplication = bookingApplication;
//             _editLockApplication = editLockApplication;
//         }

//         [Route("tbl")]
//         [HttpPost]
//         public async Task<JsonResponse<BookingTblOutput>> Tbl([Required][FromBody] BookingTblInput input)
//         {
//             return new JsonResponse<BookingTblOutput>
//             {
//                 Data = await _bookingApplication.Tbl(input)
//             };
//         }

//         [Route("query-org-address")]
//         [HttpGet]
//         public async Task<JsonResponse<BookingQueryOrgAddressOutput>> QueryOrgAddress([FromQuery] BookingQueryOrgAddressInput input)
//         {
//             return new JsonResponse<BookingQueryOrgAddressOutput>
//             {
//                 Data = await _bookingApplication.QueryOrgAddress(input)
//             };
//         }

//         [Route("save")]
//         [HttpPost]
//         public async Task<JsonResponse<BookingSaveOutput>> Save([Required][FromBody] BookingSaveInput input)
//         {
//             await _editLockApplication.ValidateCanSave("booking", input?.pk);
//             return new JsonResponse<BookingSaveOutput>
//             {
//                 Data = await _bookingApplication.Save(input)
//             };
//         }

//         [Route("convert-to-shipment")]
//         [HttpPost]
//         public async Task<JsonResponse<BookingConvertToShipmentOutput>> ConvertToShipment([Required][FromBody] BookingConvertToShipmentInput input)
//         {
//             await _editLockApplication.ValidateCanSave("booking", input?.pk);
//             return new JsonResponse<BookingConvertToShipmentOutput>
//             {
//                 Data = await _bookingApplication.ConvertToShipment(input)
//             };
//         }

//         [Route("export")]
//         [HttpPost]
//         public async Task<IActionResult> Export([Required][FromBody] BookingTblInput input)
//         {
//             var excelBytes = await _bookingApplication.Export(input);
//             return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Bookings.xlsx");
//         }

//         [Route("ocr-new-booking")]
//         [HttpPost]
//         public async Task<JsonResponse<BookingOcrNewBookingOutput>> OcrNewBooking(IFormFile file)
//         {
//             if (file == null)
//             {
//                 throw new AppException("file can not null.");
//             }
//             if (file.ContentType != "application/pdf")
//             {
//                 throw new AppException("file type incorrect.");
//             }
//             byte[] fileBytes;
//             using (var stream = file.OpenReadStream())
//             {
//                 fileBytes = stream.GetAllBytes();
//             }
//             return new JsonResponse<BookingOcrNewBookingOutput>()
//             {
//                 Data = await _bookingApplication.OcrNewBooking(file.FileName, fileBytes)
//             };
//         }
//     }
// }
