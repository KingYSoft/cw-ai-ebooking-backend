// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Shipment.Dto;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.MatchTransactions
// {
//     public interface IMatchTransactionsApplication : ISjcEBookingApplicationBase
//     {
//         Task<MatchTransactionsPageOutput> GetReceivablesForWriteOffAsync(MatchTransactionsPageInput input);
//         Task<MatchTransactionsLinesOutput> GetReceivablesLinesForWriteOffAsync(MatchTransactionsLinesInput input);
//         Task<MatchQueryOrgAddressOutput> QueryOrgAddress(MatchQueryOrgAddressInput input);
//         Task<QueryOutstandingInvoicesForMatchingOutput> QueryOutstandingInvoicesForMatchingAsync(QueryOutstandingInvoicesForMatchingInput input);
//         Task<SaveMatchWriteOffOutput> SaveMatchWriteOffAsync(SaveMatchWriteOffInput input);
//         Task<GetMatchWriteOffDetailOutput> GetMatchWriteOffDetailAsync(GetMatchWriteOffDetailInput input);
//         Task<List<BankDtoOutput>> GetWriteOffBankAsync(GetWriteOffBankInput input);
//     }
// }
