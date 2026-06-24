

// using Abp.Application.Services.Dto;
// using Abp.AutoMapper;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Share.Po;

// namespace SjcEBooking.Application.Billing.Dto
// {
//     public class BillingQueryPageOutput : PagedResultDto<BillingQueryPageDto>
//     {

//     }

//     [AutoMapFrom(typeof(JCH_JOB_CHARGE))]
//     public class BillingQueryPageDto : JchJobChargeDtoOutput
//     {
//         public string branch_code { get; set; }
//         public string branch_name { get; set; }
//         public string invoice_no { get; set; }
//         public string consolidated_invoice_ref { get; set; }
//         public string job_status { get; set; }
//         public decimal? invoice_home_amount { get; set; }
//     }
// }