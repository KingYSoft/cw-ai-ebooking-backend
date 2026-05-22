// using Facade.AspNetCore.Mvc.Authorization;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Billing;
// using SjcEBooking.Application.Billing.Dto;
// using SjcEBooking.Application.MatchTransactions;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Shipment.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using System.Collections.Generic;
// using System.Threading.Tasks;

// namespace SjcEBooking.Web.Host.Controllers
// {

//     /// <summary>
//     /// MatchTransactionsController
//     /// @auth Angie
//     /// </summary>
//     [Route("match-transactions")]
//     [NoToken]
//     public class MatchTransactionsController : SjcEBookingControllerBase
//     {
//         private readonly IMatchTransactionsApplication _matchTransactionsApplication;
//         public MatchTransactionsController(IMatchTransactionsApplication matchTransactionsApplication)
//         {
//             _matchTransactionsApplication = matchTransactionsApplication;
//         }

//         /// <summary>
//         /// 分页查询 应收/应付 账单
//         /// </summary>
//         [HttpGet]
//         [Route("query-page")]
//         public async Task<JsonResponse<MatchTransactionsPageOutput>> QueryChargeLine(
//             [FromQuery] MatchTransactionsPageInput input)
//         {
//             return new JsonResponse<MatchTransactionsPageOutput>
//             {
//                 Data = await _matchTransactionsApplication.GetReceivablesForWriteOffAsync(input)
//             };
//         }

//         /// <summary>
//         /// 根据账单主键 查询 应收/应付 明细
//         /// </summary>
//         [HttpPost]
//         [Route("query-lines")]
//         public async Task<JsonResponse<MatchTransactionsLinesOutput>> QueryChargeLine(
//              [FromBody] MatchTransactionsLinesInput input)
//         {
//             return new JsonResponse<MatchTransactionsLinesOutput>
//             {
//                 Data = await _matchTransactionsApplication.GetReceivablesLinesForWriteOffAsync(input)
//             };
//         }

//         /// <summary>
//         /// 查询结算公司（未核销INV的billing_party）
//         /// </summary>
//         [HttpGet]
//         [Route("query-org-address")]
//         public async Task<JsonResponse<MatchQueryOrgAddressOutput>> QueryOrgAddress([FromQuery] MatchQueryOrgAddressInput input)
//         {
//             return new JsonResponse<MatchQueryOrgAddressOutput>
//             {
//                 Data = await _matchTransactionsApplication.QueryOrgAddress(input)
//             };
//         }

//         /// <summary>
//         /// 查询可用于核销匹配的未核销账单
//         /// </summary>
//         [HttpPost]
//         [Route("query-outstandingInvoices")]
//         public async Task<JsonResponse<QueryOutstandingInvoicesForMatchingOutput>> QueryChargeLine(
//             [FromBody] QueryOutstandingInvoicesForMatchingInput input)
//         {
//             return new JsonResponse<QueryOutstandingInvoicesForMatchingOutput>
//             {
//                 Data = await _matchTransactionsApplication.QueryOutstandingInvoicesForMatchingAsync(input)
//             };
//         }
//         /// <summary>
//         /// 保存核销
//         /// </summary>
//         [HttpPost]
//         [Route("save-matchWriteOff")]
//         public async Task<JsonResponse<SaveMatchWriteOffOutput>> SaveMatchWriteOffAsync([FromBody] SaveMatchWriteOffInput input)
//         {
//             return new JsonResponse<SaveMatchWriteOffOutput>
//             {
//                 Data = await _matchTransactionsApplication.SaveMatchWriteOffAsync(input)
//             };
//         }

//         /// <summary>
//         /// 根据结算公司获取银行账户信息
//         /// 结算模式：mode：payment/receipt
//         /// payment = AP，取 ORG_DETAIL.bank_account
//         /// receipt = AR，取 bank
//         /// </summary>
//         [HttpPost]
//         [Route("get-writeOff-bank")]
//         public async Task<JsonResponse<List<BankDtoOutput>>> GetWriteOffBankAsync([FromBody] GetWriteOffBankInput input)
//         {
//             return new JsonResponse<List<BankDtoOutput>>
//             {
//                 Data = await _matchTransactionsApplication.GetWriteOffBankAsync(input)
//             };
//         }

//         /// <summary>
//         /// 查询核销记录详情
//         /// </summary>
//         [HttpGet]
//         [Route("detail")]
//         public async Task<JsonResponse<GetMatchWriteOffDetailOutput>> GetMatchWriteOffDetail([FromQuery] GetMatchWriteOffDetailInput input)
//         {
//             return new JsonResponse<GetMatchWriteOffDetailOutput>
//             {
//                 Data = await _matchTransactionsApplication.GetMatchWriteOffDetailAsync(input)
//             };
//         }
//     }
// }
