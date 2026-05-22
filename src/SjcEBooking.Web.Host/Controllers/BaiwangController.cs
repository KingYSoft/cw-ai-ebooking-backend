// using Facade.AspNetCore.Mvc.Authorization;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using NUglify;
// using SjcEBooking.Application.Baiwang;
// using SjcEBooking.Application.Baiwang.Dto;
// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.Web.Core.Controllers;
// using System.Collections.Generic;
// using System.Threading.Tasks;

// namespace SjcEBooking.Web.Host.Controllers;

// /// <summary>
// /// 百望发票开放平台（数电相关）代理接口。
// /// </summary>
// [Route("api/baiwang/einvoice")]
// public class BaiwangController : SjcEBookingControllerBase
// {
//     private readonly IBaiwangEinvoiceApplication _baiwangEinvoiceApplication;

//     public BaiwangController(IBaiwangEinvoiceApplication baiwangEinvoiceApplication)
//     {
//         _baiwangEinvoiceApplication = baiwangEinvoiceApplication;
//     }

//     /// <summary>
//     /// 查询数电账号登录状态（baiwang.s.einvoicebasic.getLoginResult）。
//     /// </summary>
//     [HttpPost]
//     [Route("get-login-result")]
//     [NoToken]

//     public async Task<JsonResponse<BaiwangGetLoginResultOutput>> GetLoginResult([FromBody] BaiwangGetLoginResultInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.GetLoginResultAsync(input);
//         return new JsonResponse<BaiwangGetLoginResultOutput> { Data = data };
//     }

//     /// <summary>
//     /// 数电账号统一登录（baiwang.s.einvoicebasic.unifiedLogin）。
//     /// </summary>
//     [HttpPost]
//     [Route("unified-login")]
//     [NoToken]
//     public async Task<JsonResponse<BaiwangUnifiedLoginOutput>> UnifiedLogin([FromBody] BaiwangUnifiedLoginInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.UnifiedLoginAsync(input);
//         return new JsonResponse<BaiwangUnifiedLoginOutput> { Data = data };
//     }
//     /// <summary>
//     /// 百望开票用账单头列表（INV/BILL、不过滤税务发票号、当前公司或当前分部、未作废、金额大于 0）。
//     /// 出运详情进入子页后传 <c>jobNumber</c>（与 <c>tth_job_number</c> 一致，如出运编号）可只查该单相关发票头。
//     /// </summary>
//     [HttpGet]
//     [Route("pending-tax-invoices-for-baiwang")]
//     [NoToken]
//     public async Task<JsonResponse<BaiwangQueryPendingTaxInvoicesForBaiwangOutput>> QueryPendingTaxInvoicesForBaiwang([FromQuery] BaiwangQueryPendingTaxInvoicesForBaiwangInput input)
//     {
//         return new JsonResponse<BaiwangQueryPendingTaxInvoicesForBaiwangOutput>
//         {
//             Data = await _baiwangEinvoiceApplication.QueryPendingTaxInvoicesForBaiwangAsync(input)
//         };
//     }

//     /// <summary>
//     /// 根据账单头生成百望开票接口用发票根 JSON
//     /// </summary>
//     [HttpPost]
//     [Route("baiwang-invoice-draft")]
//     [NoToken]
//     public async Task<JsonResponse<BuildBaiwangInvoiceJsonOutput>> BuildBaiwangInvoiceDraft(
//         [FromBody] BuildBaiwangInvoiceJsonInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.BuildBaiwangInvoiceJsonFromRecordAsync(input);
//         return new JsonResponse<BuildBaiwangInvoiceJsonOutput> { Data = data };
//     }


//     /// <summary>
//     /// 快速红冲（baiwang.s.outputinvoice.fastRed）。
//     /// </summary>
//     [HttpPost]
//     [Route("fast-red")]
//     [NoToken]

//     public async Task<JsonResponse<BaiwangOutputInvoiceFastRedOutput>> FastRed([FromBody] BaiwangOutputInvoiceFastRedInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.OutputInvoiceFastRedAsync(input);
//         return new JsonResponse<BaiwangOutputInvoiceFastRedOutput> { Data = data };
//     }

//     /// <summary>
//     /// 发票开具（baiwang.s.outputinvoice.invoice）。
//     /// </summary>
//     [HttpPost]
//     [Route("invoice")]
//     [NoToken]
//     public async Task<JsonResponse<BaiwangOutputInvoiceInvoiceOutput>> Invoice([FromBody] BaiwangOutputInvoiceInvoiceInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.OutputInvoiceInvoiceAsync(input);
//         return new JsonResponse<BaiwangOutputInvoiceInvoiceOutput> { Data = data };
//     }

//     /// <summary>
//     /// 发票查询（baiwang.s.outputinvoice.query）。
//     /// </summary>
//     [HttpPost]
//     [Route("query")]
//     [NoToken]
//     public async Task<JsonResponse<BaiwangOutputInvoiceQueryOutput>> Query([FromBody] BaiwangOutputInvoiceQueryInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.OutputInvoiceQueryAsync(input);
//         return new JsonResponse<BaiwangOutputInvoiceQueryOutput> { Data = data };
//     }

//     /// <summary>
//     /// 获取百望开放平台 token。
//     /// </summary>
//     [HttpPost]
//     [Route("oauth-token")]
//     [NoToken]
//     public async Task<JsonResponse<string>> GetOauthToken()
//     {
//         var token = await _baiwangEinvoiceApplication.GetOauthTokenAsync();

//         return new JsonResponse<string>
//         {
//             Data = token
//         };
//     }

//     /// <summary>
//     /// 发票结果回调(baiwang.s.callback.invoice)
//     /// </summary>
//     /// <param name="input">百望发票结果回调参数</param>
//     /// <returns>百望回调响应</returns>
//     [HttpPost]
//     [Route("invoice-callback")]
//     [NoToken]
//     public async Task<BaiwangCallbackResponse> HandleInvoiceCallbackAsync([FromBody] BaiwangInvoiceCallbackInput input)
//     {
//         return await _baiwangEinvoiceApplication
//             .HandleInvoiceCallbackAsync(input)
//             .ConfigureAwait(false);
//     }

//     /// <summary>
//     /// 获取生成vat invoice信息
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     [HttpGet("prepare-invoice")]
//     public async Task<JsonResponse<InvoicePreviewDto>> GetInvoicePreview([FromQuery] InvoiceTitleQueryInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.GetInvoicePreviewAsync(input);
//         return new JsonResponse<InvoicePreviewDto> { Data = data };
//     }

//     /// <summary>
//     /// Create VAT Invoice Draft
//     /// 创建 VAT Invoice 草稿
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     [HttpPost("create-vat-invoice")]
//     public async Task<JsonResponse<object>> CreateInvoice(
//         [FromBody] CreateVatInvoiceInput input)
//     {
//         await _baiwangEinvoiceApplication.CreateVatInvoice(input);
//         return new JsonResponse<object> { Data = true };
//     }

//     /// <summary>
//     /// Query VAT Invoice Draft
//     /// 查询 VAT Invoice 
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     [HttpPost("query-vat-invoice")]
//     public async Task<JsonResponse<List<QueryVatInvoiceDraftOutput>>> QueryInvoice([FromBody] QueryVatInvoiceDraftInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.QueryVatInvoiceDraft(input);
//         return new JsonResponse<List<QueryVatInvoiceDraftOutput>> { Data = data };
//     }

//     /// <summary>
//     /// Query VAT Invoice Draft
//     /// 查询 VAT Invoice 
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     [HttpPost("query-vat-invoice-lines")]
//     public async Task<JsonResponse<GetBaiwangInvoicedOutput>> ViewCreatedVatInvoiceLines([FromBody] ViewCreatedVatInvoiceLinesInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.ViewCreatedVatInvoiceLines(input);
//         return new JsonResponse<GetBaiwangInvoicedOutput> { Data = data };
//     }

//     /// <summary>
//     /// submit VAT Invoice Draft
//     /// 提交百望开票
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     [HttpPost("submit")]
//     public async Task<JsonResponse<BaiwangOutputInvoiceInvoiceOutput>> SubmitInvoice(
//         [FromBody] SubmitBaiwangInvoiceInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.SubmitBaiwangInvoiceAsync(input);
//         return new JsonResponse<BaiwangOutputInvoiceInvoiceOutput> { Data = data };
//     }

//     /// <summary>
//     /// batch submit VAT Invoice Draft
//     /// 批量提交百望开票
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     [HttpPost("batch-submit")]
//     public async Task<JsonResponse<List<BatchSubmitBaiwangInvoiceOutput>>> SubmitInvoice([FromBody] BatchSubmitBaiwangInvoiceInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.BatchSubmitBaiwangInvoiceAsync(input);
//         return new JsonResponse<List<BatchSubmitBaiwangInvoiceOutput>> { Data = data };
//     }

//     /// <summary>
//     /// Update VAT Invoice Draft
//     /// 修改 VAT Invoice 草稿
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     [HttpPost("update-vat-invoice")]
//     public async Task<JsonResponse<object>> UpdateVatInvoice(
//         [FromBody] CreateVatInvoiceInput input)
//     {
//         await _baiwangEinvoiceApplication.UpdateVatInvoice(input);
//         return new JsonResponse<object> { Data = true };
//     }

//     /// <summary>
//     /// red-stamped Invoice 
//     /// 开票红冲
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     [HttpPost("red-stamped-invoice")]
//     public async Task<JsonResponse<BaiwangOutputInvoiceFastRedOutput>> RedVatInvoiceAsync(
//         [FromBody] RedVatInvoiceInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.RedVatInvoiceAsync(input);
//         return new JsonResponse<BaiwangOutputInvoiceFastRedOutput> { Data = data };
//     }

//     /// <summary>
//     /// batch-red-stamped Invoice 
//     /// 批量开票红冲
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     [HttpPost("batch-red-stamped-invoice")]
//     public async Task<JsonResponse<List<BatchRedVatInvoiceOutput>>> BatchRedVatInvoiceAsync(
//         [FromBody] BatchRedVatInvoiceInput input)
//     {
//         var data = await _baiwangEinvoiceApplication.BatchRedVatInvoiceAsync(input);
//         return new JsonResponse<List<BatchRedVatInvoiceOutput>> { Data = data };
//     }

//     /// <summary>
//     /// 根据OrgHeaderPk和CodeType 查询OrgTaxCode信息
//     /// </summary>
//     /// <param name="OrgHeaderPk"></param>
//     /// <param name="CodeType"></param>
//     /// <returns></returns>
//     [HttpGet("get-org-tax")]
//     public async Task<JsonResponse<ORG_TAX_CODE>> GetOrgTaxCode(string OrgHeaderPk, string CodeType)
//     {
//         var data = await _baiwangEinvoiceApplication.GetOrgTaxCode(OrgHeaderPk, CodeType);
//         return new JsonResponse<ORG_TAX_CODE> { Data = data };
//     }

//     /// <summary>
//     /// 查询购方信息（客户信息）
//     /// AR场景下，根据 Debtor / Billing Party 查询客户开票信息
//     /// </summary>
//     /// <returns></returns>
//     [HttpGet("get-buyer--info")]
//     public async Task<JsonResponse<BuyerInvoiceTitleDto>> GetBuyerInvoiceTitleAsync(string OrgHeaderCode)
//     {
//         var data = await _baiwangEinvoiceApplication.GetBuyerInvoiceTitleAsync(OrgHeaderCode);
//         return new JsonResponse<BuyerInvoiceTitleDto> { Data = data };
//     }
//     /// <summary>
//     /// 查询销方信息
//     /// 根据 当前登陆人的 BranchPk信息去查询
//     /// </summary>
//     /// <returns></returns>
//     [HttpGet("get-seller--info")]
//     public async Task<JsonResponse<SellerInvoiceTitleDto>> GetSellerInvoiceTitleAsync()
//     {
//         var data = await _baiwangEinvoiceApplication.GetSellerInvoiceTitleAsync();
//         return new JsonResponse<SellerInvoiceTitleDto> { Data = data };
//     }
// }
