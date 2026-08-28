// using Abp.Application.Services.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Share.Po;
// using System;
// using System.Collections.Generic;

// namespace SjcEBooking.Application.MatchTransactions
// {
//     public class MatchTransactionsPageInput : PagedAndSortedResultRequestDto
//     {
//         public string Shipper { get; set; }
//         public string JobNumber { get; set; }
//         public string MatchNumber { get; set; }
//         public string Type { get; set; }
//     }
//     public class MatchTransactionsPageOutput : PagedResultDto<MatchTransactionsOutput> { }
//     public class MatchTransactionsOutput
//     {
//         public string Pk { get; set; }
//         public string Ledger { get; set; }
//         public string MatchNumber { get; set; }
//         public string BillingParty { get; set; }
//         public string Currency { get; set; }
//         public string SettledAmount { get; set; }
//         public string PaymentDate { get; set; }
//         public string Description { get; set; }
//     }

//     public class MatchTransactionsLinesInput
//     {
//         public string TthPk { get; set; }  // 账单主键
//     }
//     public class MatchTransactionsLinesOutput
//     {
//         public List<MatchTransactionsLineDto> Items { get; set; }
//     }
//     public class MatchTransactionsLineDto : TthTransactionHeaderDtoOutput
//     {
//         public string TthPk { get; set; }
//         public string Ledger { get; set; }
//         public string JobNo { get; set; }
//         public string TaxInvoiceNo { get; set; }
//         public string InvoiceNumber { get; set; }
//         public DateTime? BillingDate { get; set; }
//         public string ChargeDesc { get; set; }
//         public decimal? Outstanding { get; set; }
//         public decimal? SettlementAmountOriginal { get; set; }
//         public decimal? ExRate { get; set; }
//         public decimal? SettlementAmountHome { get; set; }
//         public string Currency { get; set; }
//         public string Description { get; set; }
//         public string ChargeCode { get; set; }
//         public string Amount { get; set; }
//         //public string Currency { get; set; }
//     }

//     #region 用于方法：查询可用于核销匹配的未核销账单
//     public class QueryOutstandingInvoicesForMatchingInput
//     {
//         public string BillingParty { get; set; }
//         public string LedgerScope { get; set; } = "BOTH";
//         public string Query { get; set; }
//         public string StatementNo { get; set; }
//         public string Currency { get; set; }
//         public string ChargeDesc { get; set; }
//         public int PageIndex { get; set; } = 1;
//         public int PageSize { get; set; } = 2000;
//         public string Sorting { get; set; }
//     }

//     public class QueryOutstandingInvoicesForMatchingOutput
//     {
//         public int TotalCount { get; set; }
//         public List<OutstandingInvoiceForMatchingDto> Items { get; set; } = new();
//     }

//     public class OutstandingInvoiceForMatchingDto
//     {
//         public string Id { get; set; }
//         public string TthPk { get; set; }
//         public string Ledger { get; set; }
//         public string JobNo { get; set; }
//         public string TaxInvoiceNo { get; set; }
//         public string InvoiceNumber { get; set; }
//         public DateTime? BillingDate { get; set; }
//         public string ChargeDesc { get; set; }
//         public decimal? Outstanding { get; set; }
//         public decimal? SettlementAmountOriginal { get; set; }
//         public decimal? ExRate { get; set; }
//         public decimal? SettlementAmountHome { get; set; }
//         public string Currency { get; set; }
//     }
//     #endregion

//     #region 用于保存核销
//     public class SaveMatchWriteOffInput
//     {
//         public string MatchNumber { get; set; }

//         /// <summary>
//         /// receipt / payment
//         /// </summary>
//         public string Mode { get; set; }

//         public string BillingParty { get; set; }

//         public string BillingPartyName { get; set; }

//         public string Description { get; set; }

//         public string BankAccountId { get; set; }

//         public string BankAccountName { get; set; }
//         public string BankPK{ get; set; }

//         public DateTime? SettleDate { get; set; }

//         public string RefNo { get; set; }

//         public string ChequeNo { get; set; }

//         public decimal? SettleAmount { get; set; }

//         public string ExRateMode { get; set; }

//         public List<SaveMatchWriteOffLineInput> Lines { get; set; } = new();
//     }
//     public class SaveMatchWriteOffLineInput
//     {
//         public string TthPk { get; set; }

//         public string Ledger { get; set; }

//         public string JobNo { get; set; }

//         public string InvoiceNumber { get; set; }

//         public decimal? WriteOffAmountOriginal { get; set; }

//         public decimal? WriteOffAmountHome { get; set; }

//         public decimal? CurrentOutstandingOriginal { get; set; }

//         public decimal? CurrentOutstandingHome { get; set; }
//     }

//     public class SaveMatchWriteOffOutput
//     {
//         public string MatchNumber { get; set; }

//         public List<string> TransactionHeaderPks { get; set; } = new();

//         public int AffectedInvoiceCount { get; set; }

//         public decimal? TotalWriteOffAmountOriginal { get; set; }

//         public decimal? TotalWriteOffAmountHome { get; set; }
//     }

//     #endregion

//     #region 核销详情查询
//     public class GetMatchWriteOffDetailInput
//     {
//         public string Pk { get; set; }
//     }

//     public class GetMatchWriteOffDetailOutput
//     {
//         public string Pk { get; set; }
//         public string MatchNumber { get; set; }
//         public string Ledger { get; set; }
//         public string Type { get; set; }
//         public string SubType { get; set; }
//         public string InvoiceNumber { get; set; }
//         public string BillingParty { get; set; }
//         public string BillingPartyName { get; set; }
//         public string Description { get; set; }
//         public string BankAccountId { get; set; }
//         public BankDtoOutput Bank { get; set; }
//         public string RefNo { get; set; }
//         public string ChequeNo { get; set; }
//         public DateTime? SettleDate { get; set; }
//         public DateTime? InvoiceDate { get; set; }
//         public DateTime? DueDate { get; set; }
//         public DateTime? FullyPaidDate { get; set; }
//         public decimal? InvoiceAmount { get; set; }
//         public decimal? SettleAmountOriginal { get; set; }
//         public decimal? SettleAmountHome { get; set; }
//         public string Currency { get; set; }
//         public decimal? ExchangeRate { get; set; }
//         public string MatchStatus { get; set; }
//         public string ExRateMode { get; set; }
//         public List<MatchWriteOffDetailLineDto> Lines { get; set; } = new();
//     }

//     public class MatchWriteOffDetailLineDto
//     {
//         public string Id { get; set; }
//         public string TthPk { get; set; }
//         public string Ledger { get; set; }
//         public string JobNo { get; set; }
//         public string TaxInvoiceNo { get; set; }
//         public string InvoiceNumber { get; set; }
//         public DateTime? BillingDate { get; set; }
//         public string ChargeDesc { get; set; }
//         public decimal? Outstanding { get; set; }
//         public decimal? SettlementAmountOriginal { get; set; }
//         public decimal? ExRate { get; set; }
//         public decimal? SettlementAmountHome { get; set; }
//         public string Currency { get; set; }
//     }
//     #endregion

//     #region 用于方法：查询结算公司（未核销INV的billing_party）

//     public class MatchQueryOrgAddressInput
//     {
//         public string query { get; set; }
//     }

//     public class MatchQueryOrgAddressOutput
//     {
//         public List<MatchQueryOrgAddressDto> list { get; set; } = new List<MatchQueryOrgAddressDto>();
//     }

//     public class MatchQueryOrgAddressDto
//     {
//         public string billing_party { get; set; }
//         public string org_code { get; set; }
//     }

//     #endregion

//     public class GetWriteOffBankInput
//     {
//         public string Mode { get; set; }           // receipt / payment
//         public string SettleCompanyName { get; set; }  // 结算公司名称
//         public string SettleCompanyCode { get; set; }  // 结算公司代码
//     }

//     public class GetWriteOffBankOutput
//     {
//         public string Pk { get; set; }
//         public string BankAccount { get; set; }
//         public string BankName { get; set; }
//         public string AccountName { get; set; }
//         public string SwiftCode { get; set; }
//         public string SourceType { get; set; }   // ORG_DETAIL / BANK
//     }

// }
