// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Baiwang.Dto
// {
//     public class GetBaiwangInvoicedOutput
//     {
//         /// <summary>
//         /// Y = 未过账（返回 Charges），N = 已过账（返回 TransactionLines）
//         /// </summary>
//         public string Draft { get; set; }

//         /// <summary>
//         /// draft=N 时返回：JCH_JOB_CHARGE 明细
//         /// </summary>
//         public List<BillingQueryPageDto> Charges { get; set; }

//         /// <summary>
//         /// draft=N 时返回：TTL_TRANSACTION_LINES 明细
//         /// </summary>
//         public List<TtlTransactionLinesDtoOutput> TransactionLines { get; set; }
//         /// <summary>
//         /// 展示lines
//         /// </summary>
//         public List<BAIWANG_INVOICE_LINES> BaiwangInvoiceLines { get; set; }
//         /// <summary>
//         /// draft=N 时返回：结算单位（来自 TTH_TRANSACTION_HEADER.tth_billing_party）
//         /// </summary>
//         public string TthBillingParty { get; set; }

//         /// <summary>
//         /// draft=N 时返回：TTH_TRANSACTION_HEADER 头信息
//         /// </summary>
//         public TthTransactionHeaderDtoOutput Head { get; set; }
//     }
// }
