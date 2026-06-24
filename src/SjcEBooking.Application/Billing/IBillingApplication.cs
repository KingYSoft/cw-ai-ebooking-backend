// using System.Collections.Generic;
// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;
// using Facade.Core.Web;
// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.Billing;

// public interface IBillingApplication : ISjcEBookingApplicationBase
// {
//     /// <summary>
//     /// 根据发票日期查询汇率（exchange_rate 表）
//     /// InvoiceDate 落在 exrate_start ~ exrate_end 范围内，且匹配 exrate_from / exrate_to，仅返回 is_active=1 的记录
//     /// </summary>
//     Task<List<ExchangeRateDtoOutput>> QueryExchangeRateByInvoiceDate(QueryExchangeRateInput input);
//     /// <summary>
//     /// 分页查询 Billing 应收应付费用
//     /// </summary>
//     /// <param name="input"></param>
//     /// <returns></returns>
//     Task<BillingQueryPageOutput> QueryMatchingchargeLine(BillingQueryInput input);



//     /// <summary>
//     /// 创建或修改应收应付账单（有pk的做修改，无pk的做新增）
//     /// </summary>
//     Task<BillingCreateOrUpdateOutput> CreateOrUpdate(BillingCreateInput input);

//     /// <summary>
//     /// 批量删除应收应付账单
//     /// </summary>
//     Task<JsonResponse> Delete(List<string> ids);

//     Task postCharge(List<string> ids);

//     /// <summary>
//     /// 生成草稿箱
//     /// </summary>
//     Task<JsonResponse> GenerateDraft(GenerateDraftInput input);

//     /// <summary>
//     /// 分页查询草稿箱数据
//     /// </summary>
//     Task<PagedResultDto<TtlTempLinesDraftOutput>> QueryDraftPage(DraftQueryInput input);

//     /// <summary>
//     /// 获取账单汇总统计（毛利率、应收账款、应付账款、利润）
//     /// </summary>
//     Task<BillingSummaryDto> GetBillingSummary(string shpPk);

//     /// <summary>
//     /// Batch generate invoice PDFs by TTL_TEMP_LINES pks, grouped by invoice number
//     /// </summary>
//     Task<GenerateInvoicePdfOutput> GenerateInvoicePdf(GenerateInvoicePdfInput input);

//     Task SendInvoiceEmail(BillingSendInvoiceEmailInput input);

//     /// <summary>
//     /// 根据发票号查询关联的 charge 明细（draft=Y 查 JCH_JOB_CHARGE，draft=N 查 TTL_TRANSACTION_LINES）
//     /// </summary>
//     Task<QueryChargesByInvoiceOutput> QueryChargesByInvoiceNo(string invoiceNo, string draft, string consolidatedInvoiceRef = null);

//     /// <summary>
//     /// 批量作废临时发票（未过账的草稿可以作废，已过账的不允许）
//     /// AR 按 ttl_temp_number 查找，AP 按 ttl_consolidated_invoice_ref 查找
//     /// </summary>
//     Task<JsonResponse> VoidInvoice(VoidInvoiceInput input);

//     /// <summary>
//     /// 编辑草稿发票：添加/修改/删除 charge 并同步 TTL_TEMP_LINES
//     /// </summary>
//     Task<JsonResponse> EditDraftInvoice(DraftInvoiceEditInput input);

//     Task<JsonResponse> GenerateDraftInvoice(GenerateDraftInput input);

//     /// <summary>
//     /// 作废正式账单
//     /// </summary>
//     /// <param name="invoiceNos"></param>
//     /// <returns></returns>
//     Task<JsonResponse> VoidPostedInvoiceAsync(List<string> invoiceNos);

//     /// <summary>
//     /// 分页查询 Transaction Header（AR/AP）
//     /// </summary>
//     Task<TransactionHeaderQueryOutput> QueryTransactionHeaderPage(TransactionHeaderQueryInput input);
// }
