
// using System;
// using Abp.Application.Services.Dto;
// using Abp.AutoMapper;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Share.Po;

// namespace SjcEBooking.Application.Approval.Dto
// {
//     public class ApprovalExchangeRateQueryPageOutput : PagedResultDto<ApprovalExchangeRateQueryPageDto>
//     {

//     }

//     public class ApprovalVoidInvoiceQueryPageOutput : PagedResultDto<ApprovalVoidInvoiceQueryPageDto>
//     {

//     }

//     public class ApprovalReOpenQueryPageOutput : PagedResultDto<ApprovalReOpenQueryPageDto>
//     {

//     }

//     [AutoMapFrom(typeof(JOB_APPROVE))]
//     public class ApprovalReOpenQueryPageDto: JobApproveDtoOutput
//     {
//         public string shipment_pk { get; set; }
//         public string shipment_name { get; set; }
//         public string shipment_no { get; set; }
//     }

//     [AutoMapFrom(typeof(JOB_APPROVE))]
//     public class ApprovalVoidInvoiceQueryPageDto: JobApproveDtoOutput
//     {
//         public string invoice_number { get; set; }
//     }

//     [AutoMapFrom(typeof(JOB_APPROVE))]
//     public class ApprovalExchangeRateQueryPageDto: JobApproveDtoOutput
//     {
//         public string exrate_currency { get; set; }
//         public string exrate_buy_rate { get; set; }
//         public string exrate_sell_rate { get; set; }
//     }
// }
