// using System.Collections.Generic;
// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.Billing.Dto;

// public class DraftInvoiceEditInput
// {
//     /// <summary>
//     /// 发票号（ttl_temp_number）
//     /// </summary>
//     public string invoiceNo { get; set; }


//     /// <summary>
//     ///
//     /// 手动填写的发票号
//     /// </summary>
//     public string temp_numbe { get;set; }


//     /// <summary>
//     /// 临时发票号
//     /// </summary>
//     public string ttl_consolidated_invoice_ref { get;set; }

//     /// <summary>
//     /// 发票日期（AP 时由用户填写，过账时写入 tth_invoice_date）
//     /// </summary>
//     public string invoice_date { get; set; }

//     /// <summary>
//     /// 要新增或修改的 charge 列表（有 pk 的做修改，无 pk 的做新增）
//     /// </summary>
//     public List<JchJobChargeCreateUpdateDtoInput> charges { get; set; }

//     /// <summary>
//     /// 要删除（作废）的 charge pk 列表
//     /// </summary>
//     public List<string> deletePks { get; set; }
// }
