using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Baiwang.Dto
{
    public class BaiwangInvoiceCallbackInput
    {
        /// <summary>
        /// 业务类型：baiwang.s.callback.invoice
        /// </summary>
        [JsonPropertyName("method")]
        public string Method { get; set; }

        /// <summary>
        /// 回调类型：01-开票成功，02-开票失败
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// 销方税号
        /// </summary>
        [JsonPropertyName("taxNo")]
        public string TaxNo { get; set; }

        /// <summary>
        /// API 协议版本，当前版本号 1.0.0
        /// </summary>
        [JsonPropertyName("version")]
        public string Version { get; set; }

        /// <summary>
        /// 请求业务参数。注意：文档里 data 是 JSON 字符串。
        /// </summary>
        [JsonPropertyName("data")]
        public string Data { get; set; }

        /// <summary>
        /// 数据签名。文档说明是 SM2 国密签名，可选。
        /// </summary>
        [JsonPropertyName("sign")]
        public string Sign { get; set; }
    }

    public class BaiwangCallbackResponse
    {
        public bool Success { get; set; }

        public string Code { get; set; }

        public string Message { get; set; }

        public static BaiwangCallbackResponse Ok()
        {
            return new BaiwangCallbackResponse
            {
                Success = true,
                Code = "0",
                Message = "success"
            };
        }

        public static BaiwangCallbackResponse Fail(string code, string message)
        {
            return new BaiwangCallbackResponse
            {
                Success = false,
                Code = code,
                Message = message
            };
        }
    }

    public class BaiwangInvoiceCallbackData
    {
        [JsonPropertyName("serialNo")]
        public string SerialNo { get; set; }

        [JsonPropertyName("orderNo")]
        public string OrderNo { get; set; }

        [JsonPropertyName("bizOrderNo")]
        public string BizOrderNo { get; set; }

        [JsonPropertyName("invoiceNo")]
        public string InvoiceNo { get; set; }

        [JsonPropertyName("digitInvoiceNo")]
        public string DigitInvoiceNo { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }
        [JsonPropertyName("redConfirmStatus")]
        public string RedConfirmStatus { get; set; }

        [JsonPropertyName("statusMessage")]
        public string StatusMessage { get; set; }
        [JsonPropertyName("redConfirmMessage")]
        public string RedConfirmMessage { get; set; }

        [JsonPropertyName("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonPropertyName("invoiceTime")]
        public string InvoiceTime { get; set; }

        [JsonPropertyName("invoiceTotalPriceTax")]
        public string InvoiceTotalPriceTax { get; set; }

        [JsonPropertyName("buyerName")]
        public string BuyerName { get; set; }

        [JsonPropertyName("sellerName")]
        public string SellerName { get; set; }

        [JsonPropertyName("taxNo")]
        public string TaxNo { get; set; }

        [JsonPropertyName("pdfUrl")]
        public string PdfUrl { get; set; }

        [JsonPropertyName("xmlUrl")]
        public string XmlUrl { get; set; }

        [JsonPropertyName("ofdUrl")]
        public string OfdUrl { get; set; }

        [JsonPropertyName("deliverShortUrl")]
        public string DeliverShortUrl { get; set; }

        [JsonPropertyName("orderDateTime")]
        public string OrderDateTime { get; set; }

        [JsonPropertyName("invoiceCode")]
        public string InvoiceCode { get; set; }

        [JsonPropertyName("invoiceTotalPrice")]
        public string InvoiceTotalPrice { get; set; }

        [JsonPropertyName("invoiceTotalTax")]
        public string InvoiceTotalTax { get; set; }

        [JsonPropertyName("buyerTaxNo")]
        public string BuyerTaxNo { get; set; }

        [JsonPropertyName("invoiceType")]
        public string InvoiceType { get; set; }

        [JsonPropertyName("invoiceTypeCode")]
        public string InvoiceTypeCode { get; set; }

        [JsonPropertyName("invoiceCheckCode")]
        public string InvoiceCheckCode { get; set; }

        [JsonPropertyName("drawer")]
        public string Drawer { get; set; }

        [JsonPropertyName("statusUpdateTime")]
        public string StatusUpdateTime { get; set; }
        [JsonPropertyName("redConfirmSerialNo")]
        public string RedConfirmSerialNo { get; set; }
        [JsonPropertyName("redInfoSerialNo")]
        public string RedInfoSerialNo { get; set; }


        [JsonPropertyName("redInvoiceNo")]
        public string RedInvoiceNo { get; set; }

        [JsonPropertyName("entryTime")]
        public string EntryTime { get; set; }

        [JsonPropertyName("invoiceDetailList")]

        public List<BaiwangInvoiceCallbackDetail> InvoiceDetailList { get; set; }
    }

    public class BaiwangInvoiceCallbackDetail
    {
        [JsonPropertyName("goodsLineNo")]
        public string GoodsLineNo { get; set; }

        [JsonPropertyName("goodsName")]
        public string GoodsName { get; set; }

        [JsonPropertyName("goodsCode")]
        public string GoodsCode { get; set; }

        [JsonPropertyName("goodsQuantity")]
        public string GoodsQuantity { get; set; }

        [JsonPropertyName("goodsPrice")]
        public string GoodsPrice { get; set; }

        [JsonPropertyName("goodsTaxRate")]
        public string GoodsTaxRate { get; set; }

        [JsonPropertyName("goodsTotalPriceTax")]
        public string GoodsTotalPriceTax { get; set; }

        [JsonPropertyName("goodsTotalPrice")]
        public string GoodsTotalPrice { get; set; }

        [JsonPropertyName("goodsTotalTax")]
        public string GoodsTotalTax { get; set; }

        [JsonPropertyName("invoiceLineNature")]
        public string InvoiceLineNature { get; set; }
    }


    public class BAIWANG_INVOICE_CALLBACK_RESULT
    {
        public string serial_no { get; set; }

        public string order_no { get; set; }

        public string biz_order_no { get; set; }

        public string invoice_no { get; set; }

        public string digit_invoice_no { get; set; }

        public string status { get; set; }

        public string status_message { get; set; }

        public string error_message { get; set; }

        public DateTime? invoice_time { get; set; }

        public decimal? invoice_total_price_tax { get; set; }

        public string buyer_name { get; set; }

        public string seller_name { get; set; }

        public string tax_no { get; set; }

        public string pdf_url { get; set; }

        public string pdf_base64 { get; set; }

        public string deliver_short_url { get; set; }

        public string xml_url { get; set; }

        public string ofd_url { get; set; }

        public string callback_type { get; set; }

        public string callback_method { get; set; }

        public string callback_version { get; set; }

        public string callback_tax_no { get; set; }

        public string callback_sign { get; set; }

        public string raw_callback_json { get; set; }

        public string raw_data_json { get; set; }

        public string file_save_status { get; set; }

        public string file_save_error { get; set; }

        public DateTime created_time { get; set; }

        public DateTime? updated_time { get; set; }
    }

    public class InvoiceShipmentInfoDto
    {
        public string BillNo { get; set; }

        public string VesselName { get; set; }

        public string VoyageNo { get; set; }

        public string Origin { get; set; }

        public string Destination { get; set; }

        public string TransportMode { get; set; }
    }
}
