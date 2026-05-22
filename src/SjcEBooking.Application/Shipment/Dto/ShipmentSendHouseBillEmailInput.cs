using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Shipment.Dto
{
    public class ShipmentSendHouseBillEmailInput
    {
        /// <summary>
        /// shp_shipment pk
        /// </summary>
        public string shipment_pk { get; set; }

        /// <summary>
        /// 获取或设置模板编码。
        /// pdf template code
        /// </summary>
        public string template_code { get; set; }
    }
}
