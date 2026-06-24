// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.Billing.Dto
// {
//     /// <summary>
//     /// 草稿箱输出 DTO，继承 TtlTempLinesDtoOutput 并增加 Draft 字段
//     /// Draft = Y 代表没有生成正式账单，Draft = N 代表已经生成了账单
//     /// </summary>
//     public class TtlTempLinesDraftOutput : TtlTempLinesDtoOutput
//     {
//         /// <summary>
//         /// 是否草稿: Y = 未生成正式账单, N = 已生成正式账单
//         /// </summary>
//         public string Draft { get; set; }

//         public string branch_code { get; set; }
//         public string branch_name { get; set; }

//         /// <summary>
//         /// 
//         /// </summary>
//         public string tth_invoice_date { get; set; }
//         public string tth_fully_paid_date { get; set; }
//         public decimal? invoice_amt { get; set; }
//         public int HasVatInvoiceDraft { get; set; }

//     }
// }
