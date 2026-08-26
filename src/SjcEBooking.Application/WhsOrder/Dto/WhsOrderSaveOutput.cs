using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using SjcEBooking.DomainService.Share.Po;
using System.Collections.Generic;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    public class WhsOrderSaveOutput : EntityDto<long>
    {
        public string pk { get; set; }
        /// <summary>
        /// order no
        /// </summary>
        public string wso_consign_no { get; set; }

        public List<WhsOrderItemSaveOutput> item_list { get; set; } = new List<WhsOrderItemSaveOutput>();
    }

    [AutoMap(typeof(WHS_ORDER_ITEM))]
    public class WhsOrderItemSaveOutput : EbookingWhsOrderItemOutput
    {
    }
}
