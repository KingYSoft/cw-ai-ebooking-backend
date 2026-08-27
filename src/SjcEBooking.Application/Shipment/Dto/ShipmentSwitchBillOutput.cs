namespace SjcEBooking.Application.Shipment.Dto
{
    /// <summary>
    /// 创建 Switch Bill 的返回结果。
    /// </summary>
    public class ShipmentSwitchBillOutput
    {
        /// <summary>
        /// Switch Bill 对应的 job_doc_data.pk。
        /// </summary>
        public string pk { get; set; }

        /// <summary>
        /// Shipment 主键。
        /// </summary>
        public string shipment_pk { get; set; }

        /// <summary>
        /// 单证类型，Switch Bill 固定为 SBL。
        /// </summary>
        public string bill_type { get; set; }

        /// <summary>
        /// true 表示本次新建，false 表示已存在 SBL 并直接返回。
        /// </summary>
        public bool created { get; set; }
    }
}
