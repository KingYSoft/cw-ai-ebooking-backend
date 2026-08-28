// using System.Collections.Generic;
// using System.Threading.Tasks;
// using SjcEBooking.Application.Approval.Dto;
// using Facade.Core.Web;

// namespace SjcEBooking.Application.Approval
// {
//     public interface IApprovalApplication : ISjcEBookingApplicationBase
//     {
//         Task<ApprovalExchangeRateQueryPageOutput> QueryExchangeRatePageAsync(ApprovalExchangeRateQueryInput input);
//         Task<ApprovalReOpenQueryPageOutput> QueryReOpenPageAsync(ApprovalReOpenQueryInput input);
//         Task<ApprovalVoidInvoiceQueryPageOutput> QueryVoidInvoicePageAsync(ApprovalVoidInvoiceQueryInput input);
//         Task<JsonResponse> ApproveReOpenAsync(ApprovalReOpenInput input);
//         Task<JsonResponse> RejectReOpenAsync(ApprovalReOpenInput input);
//         Task<JsonResponse> ApproveVoidInvoiceAsync(ApprovalVoidInvoiceInput input);
//         Task<JsonResponse> RejectVoidInvoiceAsync(ApprovalVoidInvoiceInput input);
//         Task<JsonResponse> ApproveExchangeRateAsync(ApprovalExchangeRateInput input);
//         Task<JsonResponse> RejectExchangeRateAsync(ApprovalExchangeRateInput input);
//         Task<JsonResponse> AddReOpenAsync(AddReOpenInput input);
//         Task<JsonResponse> AddVoidInvoiceAsync(AddVoidInvoiceInput input);
//         Task<JsonResponse> AddExchangeRateAsync(AddExchangeRateInput input);
//     }
// }
