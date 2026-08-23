namespace SjcEBooking.DomainService.Folders
{
    /// <summary>
    /// Blob 文件所属的业务功能。
    /// </summary>
    public enum AppBlobFunction
    {
        /// <summary>
        /// Shipment 文件。
        /// </summary>
        Shipment,

        /// <summary>
        /// Consol 文件。
        /// </summary>
        Consol,

        /// <summary>
        /// 特殊发票文件。
        /// </summary>
        SpecialInvoice,

        /// <summary>
        /// Booking 文件。
        /// </summary>
        Booking,

        /// <summary>
        /// SO 文件。
        /// </summary>
        So,

        /// <summary>
        /// 入库文件。
        /// </summary>
        Inbound,

        /// <summary>
        /// 装载计划文件。
        /// </summary>
        LoadPlan,

        /// <summary>
        /// 出库文件。
        /// </summary>
        Outbound
    }
}
