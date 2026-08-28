using System.ComponentModel.DataAnnotations;

namespace SjcEBooking.Application.Shipment.Dto
{
    /// <summary>
    /// 删除 Shipment 单条单证数据的输入参数。
    /// </summary>
    public class ShipmentDeleteDocDataInput
    {
        /// <summary>
        /// job_doc_data.pk。
        /// </summary>
        [Required]
        public string doc_data_pk { get; set; }
    }
}
