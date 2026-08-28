namespace SjcEBooking.Application.Shipment.Dto
{
    /// <summary>
    /// 单独保存 Shipment 单证数据的返回结果。
    /// </summary>
    public class ShipmentSaveDocDataOutput
    {
        /// <summary>
        /// job_doc_data.pk。
        /// </summary>
        public string doc_data_pk { get; set; }

        /// <summary>
        /// Shipment 主键。
        /// </summary>
        public string shipment_pk { get; set; }

        /// <summary>
        /// 单证类型。
        /// </summary>
        public string bill_type { get; set; }

        /// <summary>
        /// true 表示本次已更新。
        /// </summary>
        public bool updated { get; set; }
    }
}
