using Abp.Application.Services.Dto;
using Abp.Auditing;
using Abp.AutoMapper;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.WhsOrderItem.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
