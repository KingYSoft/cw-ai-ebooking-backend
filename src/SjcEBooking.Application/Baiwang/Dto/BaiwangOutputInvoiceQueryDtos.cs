using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SjcEBooking.Application.Baiwang.Dto;

/// <summary>
/// 销项发票查询（baiwang.s.outputinvoice.query，SDK 3.4.721+）。请求体与百望 PDF「二、请求业务参数」一致。
/// </summary>
public class BaiwangOutputInvoiceQueryInput
{
    /// <summary>开放平台 accessToken（仅 Query，不参与请求体 JSON）。</summary>
    //[JsonIgnore]
    public string AccessToken { get; set; }

    /// <summary>销方税号（必填）。</summary>
    public string TaxNo { get; set; }

    /// <summary>申请流水号列表（最多 100；与 <see cref="OrderNos"/> 二选一必填，都传时优先流水号）。</summary>
    public List<string> SerialNos { get; set; }

    /// <summary>开票单号列表（最多 100；与 <see cref="SerialNos"/> 二选一必填）。</summary>
    public List<string> OrderNos { get; set; }

    /// <summary>是否需要发票明细：0-否，1-是（默认不需要）。</summary>
    public string DetailMark { get; set; }
}

/// <summary>成功时百望 <c>response</c> 为发票对象数组（PDF「四、响应业务参数」）。</summary>
public class BaiwangOutputInvoiceQueryOutput
{
    public JsonElement Invoices { get; set; }
}

/// <summary>
/// 返回查询开票结果
/// </summary>
public class BAIWANG_INVOICE_RESULT  
{
    /// <summary>
    /// 百望开票流水号
    /// </summary>
    public string serial_no { get; set; }

    /// <summary>
    /// 订单号 / 开票订单号
    /// </summary>
    public string order_no { get; set; }

    /// <summary>
    /// 业务订单号
    /// </summary>
    public string biz_order_no { get; set; }

    /// <summary>
    /// 发票号码
    /// </summary>
    public string invoice_no { get; set; }

    /// <summary>
    /// 数电票号码
    /// </summary>
    public string digit_invoice_no { get; set; }

    /// <summary>
    /// 开票状态编码
    /// </summary>
    public string status { get; set; }

    /// <summary>
    /// 开票状态描述
    /// </summary>
    public string status_message { get; set; }

    /// <summary>
    /// 开票时间
    /// </summary>
    public DateTime? invoice_time { get; set; }

    /// <summary>
    /// 价税合计金额
    /// </summary>
    public decimal? invoice_total_price_tax { get; set; }

    /// <summary>
    /// 购买方名称
    /// </summary>
    public string buyer_name { get; set; }

    /// <summary>
    /// 销售方名称
    /// </summary>
    public string seller_name { get; set; }

    /// <summary>
    /// 销售方税号
    /// </summary>
    public string tax_no { get; set; }

    /// <summary>
    /// 发票 PDF 文件地址
    /// </summary>
    public string pdf_url { get; set; }

    /// <summary>
    /// PDF 文件 Base64 内容
    /// </summary>
    public string pdf_base64 { get; set; }

    /// <summary>
    /// 发票交付短链接
    /// </summary>
    public string deliver_short_url { get; set; }

    /// <summary>
    /// 百望原始发票 JSON，方便后续排查
    /// </summary>
    public string raw_invoice_json { get; set; }

    /// <summary>
    /// PDF Base64 保存状态
    /// </summary>
    public string file_save_status { get; set; }

    /// <summary>
    /// PDF Base64 保存失败原因
    /// </summary>
    public string file_save_error { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime created_time { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? updated_time { get; set; }
}

public class SaveBaiwangInvoiceQueryResultInput
{
    public JsonElement QueryResult { get; set; }

    /// <summary>
    /// 是否下载 PDF 并转 Base64 保存。
    /// 默认 true。
    /// </summary>
    public bool SavePdfBase64 { get; set; } = true;
}
public class SaveBaiwangInvoiceQueryResultOutput
{
    public int SavedCount { get; set; }

    public int UpdatedCount { get; set; }

    public List<string> SerialNos { get; set; } = new();
}