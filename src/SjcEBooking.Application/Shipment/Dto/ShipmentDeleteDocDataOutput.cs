namespace SjcEBooking.Application.Shipment.Dto
{
    /// <summary>
    /// 删除 Shipment 单条单证数据的返回结果。
    /// </summary>
    public class ShipmentDeleteDocDataOutput
    {
        /// <summary>
        /// 被删除的 job_doc_data.pk。
        /// </summary>
        public string doc_data_pk { get; set; }

        /// <summary>
        /// Shipment 主键。
        /// </summary>
        public string shipment_pk { get; set; }

        /// <summary>
        /// 被删除单证的类型。
        /// </summary>
        public string bill_type { get; set; }

        /// <summary>
        /// true 表示已删除。
        /// </summary>
        public bool deleted { get; set; }
    }
}
