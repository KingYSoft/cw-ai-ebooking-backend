// using System.Collections.Generic;
// using System.Threading.Tasks;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Approval;
// using SjcEBooking.Application.Approval.Dto;
// using SjcEBooking.Web.Core.Controllers;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     /// <summary>
//     /// Approval Management Controller
//     /// 统一入口管理 Exchange Rate、Void Invoice、Job Re-Open 三类审批
//     /// </summary>
//     [Route("api/approval-management")]
//     public class ApprovalManagementController : SjcEBookingControllerBase
//     {
//         private readonly IApprovalApplication _approvalApplication;

//         public ApprovalManagementController(IApprovalApplication approvalApplication)
//         {
//             _approvalApplication = approvalApplication;
//         }

//         #region Exchange Rate Approval

//         /// <summary>
//         /// 分页查询 Exchange Rate Approval 列表
//         /// </summary>
//         [HttpGet]
//         [Route("exchange-rate/query-page")]
//         public async Task<JsonResponse<ApprovalExchangeRateQueryPageOutput>> ExchangeRateQueryPage([FromQuery] ApprovalExchangeRateQueryInput input)
//         {
//             var data = await _approvalApplication.QueryExchangeRatePageAsync(input);
//             return new JsonResponse<ApprovalExchangeRateQueryPageOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 新增 Exchange Rate Approval 请求
//         /// </summary>
//         [HttpPost]
//         [Route("exchange-rate/add")]
//         public async Task<JsonResponse> AddExchangeRate([FromBody] AddExchangeRateInput input)
//         {
//             return await _approvalApplication.AddExchangeRateAsync(input);
//         }

//         /// <summary>
//         /// Approve 审批通过
//         /// </summary>
//         [HttpPost]
//         [Route("exchange-rate/approve")]
//         public async Task<JsonResponse> ExchangeRateApproveAsync([FromBody] ApprovalExchangeRateInput input)
//         {
//             return await _approvalApplication.ApproveExchangeRateAsync(input);
//         }

//         /// <summary>
//         /// Reject 审批拒绝
//         /// </summary>
//         [HttpPost]
//         [Route("exchange-rate/reject")]
//         public async Task<JsonResponse> ExchangeRateRejectAsync([FromBody] ApprovalExchangeRateInput input)
//         {
//             return await _approvalApplication.RejectExchangeRateAsync(input);
//         }

//         #endregion

//         #region Void Invoice Approval

//         /// <summary>
//         /// 分页查询 Void Invoice Approval 列表
//         /// </summary>
//         [HttpGet]
//         [Route("void-invoice/query-page")]
//         public async Task<JsonResponse<ApprovalVoidInvoiceQueryPageOutput>> VoidInvoiceQueryPage([FromQuery] ApprovalVoidInvoiceQueryInput input)
//         {
//             var data = await _approvalApplication.QueryVoidInvoicePageAsync(input);
//             return new JsonResponse<ApprovalVoidInvoiceQueryPageOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 批量新增 Void Invoice Approval 请求
//         /// </summary>
//         [HttpPost]
//         [Route("void-invoice/add")]
//         public async Task<JsonResponse> AddVoidInvoice([FromBody] AddVoidInvoiceInput input)
//         {
//             return await _approvalApplication.AddVoidInvoiceAsync(input);
//         }


//         /// <summary>
//         /// Approve 审批通过
//         /// </summary>
//         [HttpPost]
//         [Route("void-invoice/approve")]
//         public async Task<JsonResponse> VoidInvoiceApproveAsync([FromBody] ApprovalVoidInvoiceInput input)
//         {
//             return await _approvalApplication.ApproveVoidInvoiceAsync(input);
//         }

//         /// <summary>
//         ///  Reject 审批拒绝
//         /// </summary>
//         [HttpPost]
//         [Route("void-invoice/reject")]
//         public async Task<JsonResponse> VoidInvoiceRejectAsync([FromBody] ApprovalVoidInvoiceInput input)
//         {
//             return await _approvalApplication.RejectVoidInvoiceAsync(input);
//         }

//         #endregion

//         #region Job Re-Open Approval

//         /// <summary>
//         /// 分页查询 Re-Open Approval 列表
//         /// </summary>
//         [HttpGet]
//         [Route("reopen/query-page")]
//         public async Task<JsonResponse<ApprovalReOpenQueryPageOutput>> JobReOpenQueryPage([FromQuery] ApprovalReOpenQueryInput input)
//         {
//             var data = await _approvalApplication.QueryReOpenPageAsync(input);
//             return new JsonResponse<ApprovalReOpenQueryPageOutput>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 新增 Job Re-Open Approval 请求
//         /// </summary>
//         [HttpPost]
//         [Route("reopen/add")]
//         public async Task<JsonResponse> AddReOpen([FromBody] AddReOpenInput input)
//         {
//             return await _approvalApplication.AddReOpenAsync(input);
//         }

//         /// <summary>
//         /// Approve 审批通过
//         /// </summary>
//         [HttpPost]
//         [Route("reopen/approve")]
//         public async Task<JsonResponse> ReOpenApproveAsync([FromBody] ApprovalReOpenInput input)
//         {
//             return await _approvalApplication.ApproveReOpenAsync(input);
//         }

//         /// <summary>
//         ///  Reject 审批拒绝
//         /// </summary>
//         [HttpPost]
//         [Route("reopen/reject")]
//         public async Task<JsonResponse> ReOpenRejectAsync([FromBody] ApprovalReOpenInput input)
//         {
//             return await _approvalApplication.RejectReOpenAsync(input);
//         }

//         #endregion
//     }
// }
