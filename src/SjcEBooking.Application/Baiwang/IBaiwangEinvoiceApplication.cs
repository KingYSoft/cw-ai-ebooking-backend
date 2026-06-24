// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Baiwang.Dto;
// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.DomainService.Share.Po;
// using System.Collections.Generic;
// using System.Threading.Tasks;


// namespace SjcEBooking.Application.Baiwang;

// public interface IBaiwangEinvoiceApplication : ISjcEBookingApplicationBase
// {
//     /// <summary>
//     /// 数电账号登录状态查询（baiwang.s.einvoicebasic.getLoginResult）。
//     /// </summary>
//     Task<BaiwangGetLoginResultOutput> GetLoginResultAsync(BaiwangGetLoginResultInput input);

//     /// <summary>
//     /// 数电账号统一登录（baiwang.s.einvoicebasic.unifiedLogin）。
//     /// </summary>
//     Task<BaiwangUnifiedLoginOutput> UnifiedLoginAsync(BaiwangUnifiedLoginInput input);

//     /// <summary>
//     /// 销项发票快速红冲（baiwang.s.outputinvoice.fastRed）。
//     /// </summary>
//     Task<BaiwangOutputInvoiceFastRedOutput> OutputInvoiceFastRedAsync(BaiwangOutputInvoiceFastRedInput input);

//     /// <summary>
//     /// 销项发票开具（baiwang.s.outputinvoice.invoice）。
//     /// </summary>
//     Task<BaiwangOutputInvoiceInvoiceOutput> OutputInvoiceInvoiceAsync(BaiwangOutputInvoiceInvoiceInput input);

//     /// <summary>
//     /// 销项发票查询（baiwang.s.outputinvoice.query）。
//     /// </summary>
//     Task<BaiwangOutputInvoiceQueryOutput> OutputInvoiceQueryAsync(BaiwangOutputInvoiceQueryInput input);

//     /// 查询可对百望开票的 INV/BILL 头（不过滤 tth_tax_invoice_number；未作废、金额大于 0）：
//     /// tth_company 为当前公司，或 tth_branch 为当前分部（兼容 tth_company 为空/不一致的历史数据）。
//     /// <paramref name="jobNumber"/> 有值时仅返回 <c>tth_job_number</c> 与之相等的数据（出运详情点进某单后按作业/出运编号筛选）。
//     /// </summary>
//     Task<BaiwangQueryPendingTaxInvoicesForBaiwangOutput> QueryPendingTaxInvoicesForBaiwangAsync(BaiwangQueryPendingTaxInvoicesForBaiwangInput input);

//     /// <summary>
//     /// 根据账单头 Id 与明细生成百望销项开票（invoice）接口所需的根 JSON，可选 Overrides 合并覆盖。
//     /// </summary>
//     Task<BuildBaiwangInvoiceJsonOutput> BuildBaiwangInvoiceJsonFromRecordAsync(BuildBaiwangInvoiceJsonInput input);
//     /// <summary>
//     /// 获取百望Token
//     /// </summary>
//     /// <returns></returns>
//     Task<string> GetOauthTokenAsync();

//     /// <summary>
//     /// 开票结果回调接口
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     Task<BaiwangCallbackResponse> HandleInvoiceCallbackAsync(BaiwangInvoiceCallbackInput input);
//     /// <summary>
//     /// 本地创建vat invoice
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     Task CreateVatInvoice(CreateVatInvoiceInput input);
//     /// <summary>
//     /// 查询vat invoice
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     Task<List<QueryVatInvoiceDraftOutput>> QueryVatInvoiceDraft(QueryVatInvoiceDraftInput input);
//     /// <summary>
//     /// 查看已经创建的Invoice 明细
//     /// </summary>
//     /// <param name="invoiceNo"></param>
//     /// <param name="consolidatedInvoiceRef"></param>
//     /// <returns></returns>
//     Task<GetBaiwangInvoicedOutput> ViewCreatedVatInvoiceLines(ViewCreatedVatInvoiceLinesInput input);
//     /// <summary>
//     /// 获取create vat invoice 页面预览数据
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     Task<InvoicePreviewDto> GetInvoicePreviewAsync(InvoiceTitleQueryInput input);
//     /// <summary>
//     /// invoice submit 提交百望开票数据
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     Task<BaiwangOutputInvoiceInvoiceOutput> SubmitBaiwangInvoiceAsync(SubmitBaiwangInvoiceInput input);
//     /// <summary>
//     /// 批量开票  invoice submit 提交
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     Task<List<BatchSubmitBaiwangInvoiceOutput>> BatchSubmitBaiwangInvoiceAsync(BatchSubmitBaiwangInvoiceInput input);

//     /// <summary>
//     /// Update vat Invoice
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     Task UpdateVatInvoice(CreateVatInvoiceInput input);
//     /// <summary>
//     /// 红冲
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     Task<BaiwangOutputInvoiceFastRedOutput> RedVatInvoiceAsync(RedVatInvoiceInput input);
//     /// <summary>
//     /// 批量红冲
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     Task<List<BatchRedVatInvoiceOutput>> BatchRedVatInvoiceAsync(BatchRedVatInvoiceInput input);

//     /// <summary>
//     /// 根据OrgHeaderPk和CodeType 查询OrgTaxCode信息
//     /// </summary>
//     /// <param name="OrgHeaderPk"></param>
//     /// <param name="CodeType"></param>
//     /// <returns></returns>
//     Task<ORG_TAX_CODE> GetOrgTaxCode(string OrgHeaderPk, string CodeType);

//     /// <summary>
//     /// 查询购方信息（客户信息）
//     /// AR场景下，根据 Debtor / Billing Party 查询客户开票信息
//     /// </summary>
//     /// <returns></returns>
//     Task<BuyerInvoiceTitleDto> GetBuyerInvoiceTitleAsync(string OrgHeaderCode);
//     /// <summary>
//     /// 查询销方信息
//     /// 根据 当前登陆人的 BranchPk信息去查询
//     /// </summary>
//     /// <returns></returns>
//     Task<SellerInvoiceTitleDto> GetSellerInvoiceTitleAsync();
// }
