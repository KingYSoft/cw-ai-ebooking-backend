using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
using System.Collections.Generic;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    public class WhsOrderQueryPageOutput : PagedResultDto<EbookingWhsOrderDtoOutput>
    {
        public WhsOrderQueryPageOutput()
        {
        }

        public WhsOrderQueryPageOutput(int totalCount, IReadOnlyList<EbookingWhsOrderDtoOutput> items)
            : base(totalCount, items)
        {
        }
    }

    public class WhsOrderQueryPageDto : EbookingWhsOrderDtoOutput
    {
        public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
        public string shipper_name { get { return shipper?.add_address_name; } }
        public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
        public string consignee_name { get { return consignee?.add_address_name; } }

        public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
        public string notify_party_name { get { return notify_party?.add_address_name; } }
    }

    public class WhsOrderQueryOutput
    {
    }

    public class PageReceivedWhsOrderForLoadPlanOutput : PagedResultDto<WhsOrderForLoadPlanDto>
    {
    }

    [AutoMapFrom(typeof(WHS_ORDER))]
    public class WhsOrderForLoadPlanDto : WhsOrderDtoOutput
    {
        /// <summary>
        /// Warehouse Order Item 明细
        /// </summary>
        public List<EbookingWhsOrderItemOutput> item_list { get; set; } = new List<EbookingWhsOrderItemOutput>();
    }

    [AutoMapFrom(typeof(WHS_ORDER_ITEM))]
    public class EbookingWhsOrderItemOutput : EbookingWhsOrderItemDtoOutput
    {
        public decimal? plan_quantity { get; set; }
        public decimal? inbound_qty { get; set; }
        public decimal? available_qty { get; set; }
        public string woi_item_code { get; set; }
        public decimal? plan_package { get; set; }
        public decimal? inbound_package { get; set; }
        public decimal? available_package { get; set; }
        /// <summary>
        /// 附件名称，多个使用逗号显示
        /// </summary>
        public string whs_doc_file_names { get; set; }

        /// <summary>
        /// 附件详细信息
        /// </summary>
        public List<WhsOrderItemFileOutput> file_list { get; set; } = new List<WhsOrderItemFileOutput>();

    }
}
