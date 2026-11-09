namespace Sjc.Application.Edoc.Dto
{
    /// <summary>
    /// 仓储订单电子文档查询参数。
    /// </summary>
    public class WhsEdocSearchInput
    {
        /// <summary>
        /// 关联的 whs_order.pk。
        /// </summary>
        public string related_key { get; set; }
    }
}
