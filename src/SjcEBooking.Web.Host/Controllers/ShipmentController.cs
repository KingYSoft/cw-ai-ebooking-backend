// using Abp.IO.Extensions;
// using Facade;
// using Facade.AspNetCore.Mvc.Authorization;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Shipment;
// using SjcEBooking.Application.Shipment.Dto;
// using SjcEBooking.Application.EditLock;
// using SjcEBooking.SqlServer.EntityFrameworkCore;
// using SjcEBooking.Web.Core.Controllers;
// using System;
// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     [Route("shipment")]
//     public class ShipmentController : SjcEBookingControllerBase
//     {
//         private readonly IShipmentApplication _shipmentApplication;
//         private readonly IEditLockApplication _editLockApplication;

//         public ShipmentController(IShipmentApplication shipmentApplication,
//             IEditLockApplication editLockApplication
//          )
//         {
//             _shipmentApplication = shipmentApplication;
//             _editLockApplication = editLockApplication;
//         }

//         [Route("tbl")]
//         [HttpPost]
//         public async Task<JsonResponse<ShipmentTblOutput>> Tbl([Required][FromBody] ShipmentTblInput input)
//         {
//             return new JsonResponse<ShipmentTblOutput>
//             {
//                 Data = await _shipmentApplication.Tbl(input)
//             };
//         }

//         [Route("query-org-address")]
//         [HttpGet]
//         public async Task<JsonResponse<ShipmentQueryOrgAddressOutput>> QueryOrgAddress([FromQuery] ShipmentQueryOrgAddressInput input)
//         {
//             return new JsonResponse<ShipmentQueryOrgAddressOutput>
//             {
//                 Data = await _shipmentApplication.QueryOrgAddress(input)
//             };
//         }

//         [Route("save")]
//         [HttpPost]
//         public async Task<JsonResponse<ShipmentSaveOutput>> Save([Required][FromBody] ShipmentSaveInput input)
//         {
//             // 
//             await _editLockApplication.ValidateCanSave("shipment", input?.pk);
//             return new JsonResponse<ShipmentSaveOutput>
//             {
//                 Data = await _shipmentApplication.Save(input)
//             };
//         }

//         [Route("query-port-code")]
//         [HttpGet]
//         public async Task<JsonResponse<ShipmentQueryPortCodeOutput>> QueryPortCode([FromQuery] ShipmentQueryPortCodeInput input)
//         {
//             return new JsonResponse<ShipmentQueryPortCodeOutput>
//             {
//                 Data = await _shipmentApplication.QueryPortCode(input)
//             };
//         }

//         [Route("upload-po-xlsx")]
//         [HttpPost]
//         public async Task<JsonResponse<ShipmentPoDetailsUploadPoXlsxOutput>> UploadPoXlsx(IFormFile file)
//         {
//             if (file == null)
//             {
//                 throw new AppException("file can not null.");
//             }
//             if (file.ContentType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
//             {
//                 throw new AppException("file type incorrect.");
//             }
//             byte[] fileBytes;
//             using (var stream = file.OpenReadStream())
//             {
//                 fileBytes = stream.GetAllBytes();
//             }

//             return new JsonResponse<ShipmentPoDetailsUploadPoXlsxOutput>()
//             {
//                 Data = await _shipmentApplication.UploadPoXlsx(file.FileName, fileBytes)
//             };
//         }

//         [Route("export")]
//         [HttpPost]
//         public async Task<IActionResult> Export([Required][FromBody] ShipmentTblInput input)
//         {
//             var excelBytes = await _shipmentApplication.Export(input);
//             return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Shipments.xlsx");
//         }

//         [Route("query-consol-routing")]
//         [HttpGet]
//         public async Task<JsonResponse<ShipmentQueryConsolRoutingOutput>> QueryConsolRouting([FromQuery] ShipmentQueryConsolRoutingInput input)
//         {
//             return new JsonResponse<ShipmentQueryConsolRoutingOutput>
//             {
//                 Data = await _shipmentApplication.QueryConsolRouting(input)
//             };
//         }

//         /// <summary>
//         /// shipment change job status
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         [Route("change-job-status")]
//         [HttpPost]
//         public async Task<JsonResponse> ChangeJobStataus([Required][FromBody] ShipmentChangeJobStatausInput input)
//         {
//             await _editLockApplication.ValidateCanSave("shipment", input?.shipment_pk);
//             await _shipmentApplication.ChangeJobStataus(input);
//             return new JsonResponse();
//         }

//         /// <summary>
//         /// shipment change job status
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         [Route("send-house-bill-email")]
//         [HttpPost]
//         public async Task<JsonResponse> SendHouseBillEmail([Required][FromBody] ShipmentSendHouseBillEmailInput input)
//         {
//             await _shipmentApplication.SendHouseBillEmail(input);
//             return new JsonResponse();
//         }
//     }
// }
