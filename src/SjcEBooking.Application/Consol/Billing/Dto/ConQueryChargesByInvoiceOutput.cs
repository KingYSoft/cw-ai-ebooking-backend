// using System.Collections.Generic;
// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.Consol.Billing.Dto
// {
//     public class ConQueryChargesByInvoiceOutput
//     {
//         /// <summary>
//         /// Y = 未过账(返回 Charges), N = 已过账(返回 TransactionLines)
//         /// </summary>
//         public string Draft { get; set; }

//         /// <summary>
//         /// draft=Y 时返回: JCH_CON_CHARGE 明细 (带 cost_items 子表)
//         /// </summary>
//         public List<ConBillingQueryPageDto> Charges { get; set; }

//         /// <summary>
//         /// draft=N 时返回: TTL_TRANSACTION_LINES 明细
//         /// </summary>
//         public List<TtlTransactionLinesDtoOutput> TransactionLines { get; set; }

//         /// <summary>
//         /// draft=N 时返回: 结算单位
//         /// </summary>
//         public string TthBillingParty { get; set; }

//         /// <summary>
//         /// draft=N 时返回: TTH_TRANSACTION_HEADER 头信息
//         /// </summary>
//         public TthTransactionHeaderDtoOutput Head { get; set; }
//     }
// }
