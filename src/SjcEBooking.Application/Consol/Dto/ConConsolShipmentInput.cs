using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SjcEBooking.Application.Consol.Dto
{
    /// <summary>
    /// 子表绑定/解绑输入 DTO
    /// </summary>
    public class ConConsolShipmentInput
    {
        /// <summary>
        /// Consol 业务主键
        /// </summary>
        [Required]
        public string consol_pk { get; set; }

        /// <summary>
        /// Shipment 业务主键列表（支持多个）
        /// </summary>
        [Required]
        public List<string> shipment_pks { get; set; }
    }
}
