// using Abp.Application.Services.Dto;
// using Facade.Core.Web;
// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.Application.Consol.Billing.Dto;
// using System.Collections.Generic;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Consol.Billing
// {
//     /// <summary>
//     /// Consol 账单 应用服务接口
//     /// 在 Consol 模块下复刻 Billing 的"费用 CRUD + 查询" 与 "草稿发票流程" + 过账
//     /// 与 Billing 不同点:
//     /// 1) JCH_CON_CHARGE 直接挂在 CON_CONSOL 上, 不经过 JOB_JOB (复用 jch_job 字段存 con_pk)
//     /// 2) 一个 Consol 可关联多个 Shipment, 每条主 charge 下挂多条 CON_COST 子表(consol_cost_owner = jch.pk, parent_id = shp.pk)
//     /// </summary>
//     public interface IConBillingApplication : ISjcEBookingApplicationBase
//     {
//         /// <summary>
//         /// 分页查询 Consol 应收应付费用 (主表 + 子表 cost_items 一次返回)
//         /// </summary>
//         Task<ConBillingQueryPageOutput> QueryMatchingchargeLine(ConBillingQueryInput input);

//         /// <summary>
//         /// 创建或修改费用 (主表 + 子表 cost_items 一起增量保存)
//         /// 主表: 有 pk 修改, 无 pk 新增, 前端没传的逻辑删除, 已锁定跳过
//         /// 子表: 有 pk 修改, 无 pk 新增, 前端没传的作废 (is_cancelled = 1)
//         /// </summary>
//         Task<ConBillingCreateOrUpdateOutput> CreateOrUpdate(ConBillingCreateInput input);

//         /// <summary>
//         /// 批量删除费用 (有草稿关联的抛异常, 同时作废子表)
//         /// </summary>
//         Task<JsonResponse> Delete(List<string> ids);

//         /// <summary>
//         /// 生成草稿发票 (按 BillingParty + LineType 分组, 仅针对主表 charge)
//         /// </summary>
//         Task<JsonResponse> GenerateDraftInvoice(ConGenerateDraftInput input);

//         /// <summary>
//         /// 分页查询草稿箱
//         /// </summary>
//         Task<PagedResultDto<ConTtlTempLinesDraftOutput>> QueryDraftPage(ConDraftQueryInput input);

//         /// <summary>
//         /// 作废草稿发票
//         /// </summary>
//         Task<JsonResponse> VoidInvoice(ConVoidInvoiceInput input);

//         /// <summary>
//         /// 编辑草稿发票 (新增/修改/删除)
//         /// </summary>
//         Task<JsonResponse> EditDraftInvoice(ConDraftInvoiceEditInput input);

//         /// <summary>
//         /// 过账: 将草稿箱 (CON_TEMP_LINES) 中选中的明细生成正式交易记录
//         /// AR 发票日期取当前日期, AP 取用户填写的 tax_date
//         /// </summary>
//         Task postCharge(List<string> pks);

//         /// <summary>
//         /// 根据发票号查询关联的 charge 明细 (带 cost_items 子表)
//         /// draft=Y 查草稿; draft=N 查正式账单 TTL_TRANSACTION_LINES
//         /// </summary>
//         Task<ConQueryChargesByInvoiceOutput> QueryChargesByInvoiceNo(
//             string invoiceNo, string draft, string consolidatedInvoiceRef = null);

//         /// <summary>
//         /// 批量生成发票 PDF
//         /// AR 按 ttl_temp_number 分组, AP 按 ttl_consolidated_invoice_ref 分组
//         /// 每个发票号取一条代表行 pk, 调用 PdfApplication 生成
//         /// </summary>
//         Task<ConGenerateInvoicePdfOutput> GenerateInvoicePdf(ConGenerateInvoicePdfInput input);
//         /// 获取账单汇总统计（毛利率、应收账款、应付账款、利润）
//         /// </summary>
//         /// <param name="consolPk"></param>
//         /// <returns></returns>
//         Task<BillingSummaryDto> GetBillingSummary(string consolPk);

//         // /// <summary>
//         // /// 根据发票号查询关联的 charge 明细（draft=Y 查 JCH_JOB_CHARGE，draft=N 查 TTL_TRANSACTION_LINES）
//         // /// </summary>
//         // Task<QueryChargesByInvoiceOutput> QueryChargesByInvoiceNo(string invoiceNo, string draft, string consolidatedInvoiceRef = null);

//     }
// }
