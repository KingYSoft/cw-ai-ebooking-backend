using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.PoManagement.Dto;

/// <summary>
/// PO搜索查询输入
/// </summary>
public class PoSearchInput : PagedAndSortedResultRequestDto
{
    /// <summary>
    /// PO号
    /// </summary>
    public string po_number { get; set; }

    /// <summary>
    /// 买家名称
    /// </summary>
    public string buyer_name { get; set; }

    /// <summary>
    /// 卖家名称
    /// </summary>
    public string seller_name { get; set; }

    /// <summary>
    /// 订单状态
    /// </summary>
    public string order_status { get; set; }

    /// <summary>
    /// 订单日期开始
    /// </summary>
    public string order_date_from { get; set; }

    /// <summary>
    /// 订单日期结束
    /// </summary>
    public string order_date_to { get; set; }

    /// <summary>
    /// 起运地
    /// </summary>
    public string origin { get; set; }

    /// <summary>
    /// 目的地
    /// </summary>
    public string destination { get; set; }
}
