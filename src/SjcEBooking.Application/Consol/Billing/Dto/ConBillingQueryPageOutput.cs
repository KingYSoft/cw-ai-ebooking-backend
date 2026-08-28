// using System.Collections.Generic;
// using Abp.Application.Services.Dto;
// using Abp.AutoMapper;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Share.Po;

// namespace SjcEBooking.Application.Consol.Billing.Dto
// {
//     public class ConBillingQueryPageOutput : PagedResultDto<ConBillingQueryPageDto>
//     {
//     }

//     [AutoMapFrom(typeof(JCH_CON_CHARGE))]
//     public class ConBillingQueryPageDto : JchConChargeDtoOutput
//     {
//         public string branch_code { get; set; }
//         public string branch_name { get; set; }
//         public string invoice_no { get; set; }
//         public string consolidated_invoice_ref { get; set; }
//         public decimal? invoice_home_amount { get; set; }

//         /// <summary>
//         /// 子表: 该 charge 按 shipment 分摊的明细 (CON_COST.consol_cost_owner = jch.pk)
//         /// </summary>
//         public List<ConCostDtoOutput> cost_items { get; set; }
//     }
// }
