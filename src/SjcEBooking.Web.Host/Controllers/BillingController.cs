// using System.Collections.Generic;
// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;
// using Facade.AspNetCore.Mvc.Authorization;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Billing;
// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.Application.EditLock;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Web.Core.Controllers;

// namespace SjcEBooking.Web.Host.Controllers;

// /// <summary>
// /// BillingController
// /// @auth jay
// /// </summary>
// [Route("api/billing")]
// public class BillingController : SjcEBookingControllerBase
// {
//     private readonly IBillingApplication _billingApplication;
//     private readonly IEditLockApplication _editLockApplication;

//     public BillingController(
//         IBillingApplication billingApplication,
//         IEditLockApplication editLockApplication)
//     {
//         _billingApplication = billingApplication;
//         _editLockApplication = editLockApplication;
//     }

//     /// <summary>
//     /// 分页查询 应收/应付 账单
//     /// </summary>
//     [HttpGet]
//     [Route("query-page")]
//     public async Task<JsonResponse<BillingQueryPageOutput>> QueryChargeLine(
//         [FromQuery] BillingQueryInput input)
//     {
//         return new JsonResponse<BillingQueryPageOutput>
//         {
//             Data = await _billingApplication.QueryMatchingchargeLine(input)
//         };
//     }


//     /// <summary>
//     /// 创建或修改 应收/应付 账单（有pk的做修改，无pk的做新增）
//     /// </summary>
//     [HttpPost]
//     [Route("create-or-update")]
//     public async Task<JsonResponse<BillingCreateOrUpdateOutput>> CreateOrUpdate([FromBody] BillingCreateInput input)
//     {
//         await _editLockApplication.ValidateCanSave("shipment", input?.shp_pk);
//         var data = await _billingApplication.CreateOrUpdate(input);
//         return new JsonResponse<BillingCreateOrUpdateOutput>
//         {
//             Data = data
//         };
//     }


//     /// <summary>
//     /// 生成草稿箱
//     /// </summary>
//     [HttpPost]
//     [Route("generate-draft")]
//     public async Task<JsonResponse> GenerateDraft([FromBody] GenerateDraftInput input)
//     {
//         return await _billingApplication.GenerateDraft(input);
//     }

//     /// <summary>
//     /// 批量删除 应收/应付 账单
//     /// </summary>
//     [HttpDelete]
//     [Route("delete")]
//     public async Task<JsonResponse> Delete([FromBody] List<string> ids)
//     {
//         return await _billingApplication.Delete(ids);
//     }


//     /// <summary>
//     /// 分页查询草稿箱数据
//     /// </summary>
//     [HttpGet]
//     [Route("query-draft-page")]
//     public async Task<JsonResponse<PagedResultDto<TtlTempLinesDraftOutput>>> QueryDraftPage(
//         [FromQuery] DraftQueryInput input)
//     {
//         var data = await _billingApplication.QueryDraftPage(input);
//         return new JsonResponse<PagedResultDto<TtlTempLinesDraftOutput>>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 获取账单汇总统计（毛利率、应收账款、应付账款、利润）
//     /// </summary>
//     [HttpGet]
//     [Route("summary")]
//     public async Task<JsonResponse<BillingSummaryDto>> GetBillingSummary([FromQuery] string shpPk)
//     {
//         var data = await _billingApplication.GetBillingSummary(shpPk);
//         return new JsonResponse<BillingSummaryDto>
//         {
//             Data = data
//         };
//     }




//     /// <summary>
//     /// post charge
//     /// </summary>
//     /// <returns></returns>
//     [HttpPost]
//     [Route("postCharge")]
//     public async Task<JsonResponse> postCharge([FromBody] GenerateDraftInput input)
//     {
//         await _billingApplication.postCharge(input.pks);
//         return new JsonResponse();
//     }

//     /// <summary>
//     /// 根据发票号查询关联的 charge 明细（draft=Y 查 JCH_JOB_CHARGE，draft=N 查 TTL_TRANSACTION_LINES）
//     /// </summary>
//     [HttpGet]
//     [Route("query-charges-by-invoice")]
//     public async Task<JsonResponse<QueryChargesByInvoiceOutput>> QueryChargesByInvoiceNo(
//         [FromQuery] string invoiceNo, [FromQuery] string draft = "Y", [FromQuery] string consolidatedInvoiceRef = null)
//     {
//         var data = await _billingApplication.QueryChargesByInvoiceNo(invoiceNo, draft, consolidatedInvoiceRef);
//         return new JsonResponse<QueryChargesByInvoiceOutput>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 批量作废临时发票（AR 按 ttl_temp_number，AP 按 ttl_consolidated_invoice_ref）
//     /// </summary>
//     [HttpPost]
//     [Route("void-invoice")]
//     public async Task<JsonResponse> VoidInvoice([FromBody] VoidInvoiceInput input)
//     {
//         return await _billingApplication.VoidInvoice(input);
//     }

//     /// <summary>
//     /// 编辑草稿发票：添加/修改/删除 charge 并同步 TTL_TEMP_LINES
//     /// </summary>
//     [HttpPost]
//     [Route("edit-draft-invoice")]
//     public async Task<JsonResponse> EditDraftInvoice([FromBody] DraftInvoiceEditInput input)
//     {
//         return await _billingApplication.EditDraftInvoice(input);
//     }

//     /// <summary>
//     /// Batch generate invoice PDFs by invoice number (ttl_temp_number)
//     /// </summary>
//     [HttpPost]
//     [Route("generate-invoice-pdf")]
//     [NoToken]
//     public async Task<JsonResponse<GenerateInvoicePdfOutput>> GenerateInvoicePdf([FromBody] GenerateInvoicePdfInput input)
//     {
//         return new JsonResponse<GenerateInvoicePdfOutput>
//         {
//             Data = await _billingApplication.GenerateInvoicePdf(input)
//         };
//     }

//     /// <summary>
//     /// Send one generated invoice PDF by email.
//     /// </summary>
//     [HttpPost]
//     [Route("send-invoice-email")]
//     public async Task<JsonResponse> SendInvoiceEmail([FromBody] BillingSendInvoiceEmailInput input)
//     {
//         await _billingApplication.SendInvoiceEmail(input);
//         return new JsonResponse();
//     }

//     /// <summary>
//     /// 生成invoice草稿箱
//     /// </summary>
//     [HttpPost]
//     [Route("generate-invoice-draft")]
//     public async Task<JsonResponse> GenerateDraftInvoice([FromBody] GenerateDraftInput input)
//     {
//         return await _billingApplication.GenerateDraftInvoice(input);
//     }

//     /// <summary>
//     /// 批量作废正式发票
//     /// </summary>
//     [HttpPost]
//     [Route("void-posted-invoice")]
//     public async Task<JsonResponse> VoidPostedInvoiceAsync([FromBody] List<string> invoiceNos)
//     {
//         return await _billingApplication.VoidPostedInvoiceAsync(invoiceNos);
//     }

//     /// <summary>
//     /// 根据发票日期查询汇率
//     /// </summary>
//     [HttpGet]
//     [Route("query-exchange-rate")]
//     public async Task<JsonResponse<List<ExchangeRateDtoOutput>>> QueryExchangeRateByInvoiceDate(
//         [FromQuery] QueryExchangeRateInput input)
//     {
//         var data = await _billingApplication.QueryExchangeRateByInvoiceDate(input);
//         return new JsonResponse<List<ExchangeRateDtoOutput>>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 分页查询 Transaction Header（AR/AP）
//     /// </summary>
//     [HttpGet]
//     [Route("query-transaction-header-page")]
//     public async Task<JsonResponse<TransactionHeaderQueryOutput>> QueryTransactionHeaderPage(
//         [FromQuery] TransactionHeaderQueryInput input)
//     {
//         var data = await _billingApplication.QueryTransactionHeaderPage(input);
//         return new JsonResponse<TransactionHeaderQueryOutput>
//         {
//             Data = data
//         };
//     }
// }
