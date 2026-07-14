using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    public class WhsOrderDetailOutput : EbookingWhsOrderDtoOutput
    {
        public List<EbookingWhsOrderItemDtoOutput> item_list { get; set; } = new List<EbookingWhsOrderItemDtoOutput>();

        public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
        public string shipper_name { get { return shipper?.add_address_name; } }
        public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
        public string consignee_name { get { return consignee?.add_address_name; } }

        public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
        public string notify_party_name { get { return notify_party?.add_address_name; } }

        /// <summary>
        /// 根据 market 关联
        /// </summary>
        public string wso_plant_id { get; set; }
    }
}
