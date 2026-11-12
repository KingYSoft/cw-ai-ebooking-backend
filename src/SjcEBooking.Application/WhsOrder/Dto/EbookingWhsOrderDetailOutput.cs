using Abp.AutoMapper;
using Sjc.Application.WhsMarket.Dto;
using Sjc.Application.WhsOrder.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
using System.Collections.Generic;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    [AutoMapFrom(typeof(EBOOKING_WHS_ORDER))]
    public class EbookingWhsOrderDetailOutput : EbookingWhsOrderDtoOutput
    {
        public List<EbookingWhsOrderItemOutput> item_list { get; set; } = new List<EbookingWhsOrderItemOutput>();
        public WhsOrderAddressInput factory { get; set; } = new WhsOrderAddressInput();
        public WhsOrderAddressInput shipper { get; set; } = new WhsOrderAddressInput();
        public string shipper_name { get { return shipper?.add_address_name; } }
        public WhsOrderAddressInput consignee { get; set; } = new WhsOrderAddressInput();
        public string consignee_name { get { return consignee?.add_address_name; } }
        public WhsOrderAddressInput notify_party { get; set; } = new WhsOrderAddressInput();
        public string notify_party_name { get { return notify_party?.add_address_name; } }
        /// <summary>
        /// 根据 market 关联
        /// </summary>
        public string wso_plant_id { get; set; }
        public string document_pk { get; set; }
        public List<WhsOrderContainerDtoOutput> so_container { get; set; }
        public string wso_warehouse_code { get; set; }
        public WhsMarkeDtoInput market { get; set; }
    }
}
