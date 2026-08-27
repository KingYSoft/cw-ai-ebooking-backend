using System.ComponentModel.DataAnnotations;

namespace SjcEBooking.Application.Shipment.Dto
{
    /// <summary>
    /// 创建 Switch Bill 的输入参数。
    /// </summary>
    public class ShipmentSwitchBillInput
    {
        /// <summary>
        /// Shipment 主键，对应 shp_shipment.pk。
        /// </summary>
        [Required]
        public string shipment_pk { get; set; }
    }
}
