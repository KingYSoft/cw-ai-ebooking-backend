namespace SjcEBooking.Application.Billing.Dto;

/// <summary>
/// 账单汇总 DTO（包含四个关键财务指标）
/// </summary>
public class BillingSummaryDto
{
    /// <summary>
    /// 毛利率（百分比），计算公式：(AR - AP) / AR × 100%
    /// </summary>
    public decimal grossProfitMargin { get; set; }

    /// <summary>
    /// 应收账款（Accounts Receivable）- 应向客户收取的款项
    /// </summary>
    public decimal ar { get; set; }

    /// <summary>
    /// 应付账款（Accounts Payable）- 应支付给供应商的款项
    /// </summary>
    public decimal ap { get; set; }

    /// <summary>
    /// 利润，计算公式：AR - AP
    /// </summary>
    public decimal profits { get; set; }
    
    public string home_currency{get;set;}
}
