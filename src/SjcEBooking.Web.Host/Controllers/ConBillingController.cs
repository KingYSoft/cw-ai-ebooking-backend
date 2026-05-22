// using Abp.Application.Services.Dto;
// using Facade.AspNetCore.Mvc.Authorization;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.Application.Consol.Billing;
// using SjcEBooking.Application.Consol.Billing.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using System.Collections.Generic;
// using System.Threading.Tasks;

// namespace SjcEBooking.Web.Host.Controllers;

// /// <summary>
// /// ConBillingController — Consol 模块账单接口
// /// 与 BillingController 区别: 费用直接挂在 CON_CONSOL 上, 不经过 JOB_JOB
// /// @auth jay
// /// </summary>
// [Route("api/con-billing")]
// public class ConBillingController : SjcEBookingControllerBase
// {
//     private readonly IConBillingApplication _conBillingApplication;

//     public ConBillingController(IConBillingApplication conBillingApplication)
//     {
//         _conBillingApplication = conBillingApplication;
//     }

//     /// <summary>
//     /// 分页查询 Consol 关联的 应收/应付 费用
//     /// </summary>
//     [HttpGet]
//     [Route("query-page")]
//     public async Task<JsonResponse<ConBillingQueryPageOutput>> QueryChargeLine(
//         [FromQuery] ConBillingQueryInput input)
//     {
//         return new JsonResponse<ConBillingQueryPageOutput>
//         {
//             Data = await _conBillingApplication.QueryMatchingchargeLine(input)
//         };
//     }

//     /// <summary>
//     /// 创建或修改 费用 (有 pk 修改, 无 pk 新增, 前端没传的逻辑删除, 已锁定跳过)
//     /// </summary>
//     [HttpPost]
//     [Route("create-or-update")]
//     public async Task<JsonResponse<ConBillingCreateOrUpdateOutput>> CreateOrUpdate(
//         [FromBody] ConBillingCreateInput input)
//     {
//         var data = await _conBillingApplication.CreateOrUpdate(input);
//         return new JsonResponse<ConBillingCreateOrUpdateOutput>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 批量删除费用 (有草稿关联的抛异常)
//     /// </summary>
//     [HttpDelete]
//     [Route("delete")]
//     public async Task<JsonResponse> Delete([FromBody] List<string> ids)
//     {
//         return await _conBillingApplication.Delete(ids);
//     }

//     /// <summary>
//     /// 生成草稿发票 (按 BillingParty + LineType 分组)
//     /// </summary>
//     [HttpPost]
//     [Route("generate-invoice-draft")]
//     public async Task<JsonResponse> GenerateDraftInvoice([FromBody] ConGenerateDraftInput input)
//     {
//         return await _conBillingApplication.GenerateDraftInvoice(input);
//     }

//     /// <summary>
//     /// 分页查询草稿箱
//     /// </summary>
//     [HttpGet]
//     [Route("query-draft-page")]
//     public async Task<JsonResponse<PagedResultDto<ConTtlTempLinesDraftOutput>>> QueryDraftPage(
//         [FromQuery] ConDraftQueryInput input)
//     {
//         var data = await _conBillingApplication.QueryDraftPage(input);
//         return new JsonResponse<PagedResultDto<ConTtlTempLinesDraftOutput>>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 作废草稿发票 (已过账的不允许)
//     /// </summary>
//     [HttpPost]
//     [Route("void-invoice")]
//     public async Task<JsonResponse> VoidInvoice([FromBody] ConVoidInvoiceInput input)
//     {
//         return await _conBillingApplication.VoidInvoice(input);
//     }

//     /// <summary>
//     /// 编辑草稿发票 (支持 新增/修改/删除)
//     /// </summary>
//     [HttpPost]
//     [Route("edit-draft-invoice")]
//     public async Task<JsonResponse> EditDraftInvoice([FromBody] ConDraftInvoiceEditInput input)
//     {
//         return await _conBillingApplication.EditDraftInvoice(input);
//     }

//     /// <summary>
//     /// 过账 (生成 TTH + TTL_TRANSACTION_LINES, 锁定 charge)
//     /// </summary>
//     [HttpPost]
//     [Route("postCharge")]
//     public async Task<JsonResponse> PostCharge([FromBody] ConGenerateDraftInput input)
//     {
//         await _conBillingApplication.postCharge(input.pks);
//         return new JsonResponse();
//     }

//     /// <summary>
//     /// 根据发票号查询关联的 charge 明细 (带子表 cost_items)
//     /// </summary>
//     [HttpGet]
//     [Route("query-charges-by-invoice")]
//     public async Task<JsonResponse<ConQueryChargesByInvoiceOutput>> QueryChargesByInvoiceNo(
//         [FromQuery] string invoiceNo,
//         [FromQuery] string draft = "Y",
//         [FromQuery] string consolidatedInvoiceRef = null)
//     {
//         var data = await _conBillingApplication.QueryChargesByInvoiceNo(invoiceNo, draft, consolidatedInvoiceRef);
//         return new JsonResponse<ConQueryChargesByInvoiceOutput>
//         {
//             Data = data
//         };
//     }
//     /// 获取账单汇总统计（毛利率、应收账款、应付账款、利润）
//     /// </summary>
//     [HttpGet]
//     [Route("summary")]
//     public async Task<JsonResponse<BillingSummaryDto>> GetBillingSummary([FromQuery] string consolPk)
//     {
//         var data = await _conBillingApplication.GetBillingSummary(consolPk);
//         return new JsonResponse<BillingSummaryDto>
//         {
//             Data = data
//         };
//     }

//     /// <summary>
//     /// 批量生成发票 PDF (按发票号分组, 每个发票号生成一个 PDF)
//     /// </summary>
//     [HttpPost]
//     [Route("generate-invoice-pdf")]
//     public async Task<JsonResponse<ConGenerateInvoicePdfOutput>> GenerateInvoicePdf(
//         [FromBody] ConGenerateInvoicePdfInput input)
//     {
//         return new JsonResponse<ConGenerateInvoicePdfOutput>
//         {
//             Data = await _conBillingApplication.GenerateInvoicePdf(input)
//         };
//     }
//     // /// 根据发票号查询关联的 charge 明细（draft=Y 查 JCH_CON_CHARGE，draft=N 查 TTL_TRANSACTION_LINES）
//     // /// </summary>
//     // [HttpGet]
//     // [Route("query-charges-by-invoice")]
//     // public async Task<JsonResponse<QueryChargesByInvoiceOutput>> QueryChargesByInvoiceNo(
//     //     [FromQuery] string invoiceNo, [FromQuery] string draft = "Y", [FromQuery] string consolidatedInvoiceRef = null)
//     // {
//     //     var data = await _conBillingApplication.QueryChargesByInvoiceNo(invoiceNo, draft, consolidatedInvoiceRef);
//     //     return new JsonResponse<QueryChargesByInvoiceOutput>
//     //     {
//     //         Data = data
//     //     };
//     // }
// }
