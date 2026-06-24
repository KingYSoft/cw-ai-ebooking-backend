// using System.Collections.Generic;

// namespace SjcEBooking.Application.Consol.Billing.Dto
// {
//     public class ConDraftInvoiceEditInput
//     {
//         /// <summary>
//         /// 发票号 (ttl_temp_number)
//         /// </summary>
//         public string invoiceNo { get; set; }

//         /// <summary>
//         /// 手动填写的发票号 (AP 用)
//         /// </summary>
//         public string temp_numbe { get; set; }

//         /// <summary>
//         /// 临时发票号 (AP 用)
//         /// </summary>
//         public string ttl_consolidated_invoice_ref { get; set; }

//         /// <summary>
//         /// 发票日期
//         /// </summary>
//         public string invoice_date { get; set; }

//         /// <summary>
//         /// 要新增或修改的 charge 列表 (每条 charge 可携带 cost_items)
//         /// </summary>
//         public List<ConChargeWithCostInput> charges { get; set; }

//         /// <summary>
//         /// 要删除的 charge pk 列表
//         /// </summary>
//         public List<string> deletePks { get; set; }
//     }
// }
