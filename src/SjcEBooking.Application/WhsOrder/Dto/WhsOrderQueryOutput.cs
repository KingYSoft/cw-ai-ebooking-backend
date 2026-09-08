using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
using System.Collections.Generic;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    public class WhsOrderQueryPageOutput : PagedResultDto<EbookingWhsOrderQueryPageDto>
    {
    }

    [AutoMapFrom(typeof(EBOOKING_WHS_ORDER))]
    public class EbookingWhsOrderQueryPageDto : EbookingWhsOrderDtoOutput
    {
        public int so_release { get; set; }
        public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
        public string shipper_name { get { return shipper?.add_address_name; } }
        public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
        public string consignee_name { get { return consignee?.add_address_name; } }

        public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
        public string notify_party_name { get { return notify_party?.add_address_name; } }

        /// <summary>
        /// Warehouse Code
        /// </summary>
        public string wso_warehouse_code { get; set; }
    }

    [AutoMapFrom(typeof(EBOOKING_WHS_ORDER_ITEM))]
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
