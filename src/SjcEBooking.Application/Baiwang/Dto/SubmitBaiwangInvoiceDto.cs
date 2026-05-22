using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Baiwang.Dto
{
    #region submit vat invoice ：docing baiwang

    public class BatchSubmitBaiwangInvoiceInput
    {
        public List<SubmitBaiwangInvoiceInput> Items { get; set; }
    }
    /// <summary>
    /// 提交 VAT Invoice 到百望开票
    /// 注意：Submit 时应以本地已 Create 的 DISPLAY 行为准，
    /// 前端传入的 Details 可作为兼容字段，不建议作为最终开票明细来源。
    /// </summary>
    public class SubmitBaiwangInvoiceInput
    {
        /// <summary>
        /// 百望 AccessToken
        /// 一般后端通过 GetOauthTokenAsync 获取，前端可不传。
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// 业务订单号 / 原业务发票号
        /// 对应：
        /// TTH_TRANSACTION_HEADER.tth_number
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 业务流水号 / 外部业务单号
        /// 可对应：
        /// TTH_TRANSACTION_HEADER.tth_tax_invoice_number
        /// </summary>
        public string BizOrderNo { get; set; }

        /// <summary>
        /// 订单时间
        /// 格式示例：
        /// yyyy-MM-dd HH:mm:ss
        /// 不传时默认当前时间。
        /// </summary>
        public string OrderDateTime { get; set; }

        /// <summary>
        /// 发票类型
        /// 默认：1
        /// 具体含义以百望接口文档为准。
        /// </summary>
        public string InvoiceType { get; set; } = "1";

        /// <summary>
        /// 发票类型代码
        /// 默认：02
        /// 具体含义以百望接口文档为准。
        /// </summary>
        public string InvoiceTypeCode { get; set; } = "02";

        /// <summary>
        /// 含税标识
        /// 默认：0
        /// 0 = 不含税
        /// 1 = 含税
        /// 具体以百望接口文档为准。
        /// </summary>
        public string PriceTaxMark { get; set; } = "0";

        /// <summary>
        /// 销方信息
        /// </summary>
        public SellerInvoiceInfo Seller { get; set; }

        /// <summary>
        /// 购买方信息
        /// </summary>
        public BuyerInvoiceInfo Buyer { get; set; }

        /// <summary>
        /// 合计金额，不含税
        /// 提交时建议以后端 DISPLAY 行汇总金额为准。
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 合计税额
        /// 提交时建议以后端 DISPLAY 行汇总税额为准。
        /// </summary>
        public decimal TotalTax { get; set; }

        /// <summary>
        /// 价税合计
        /// = TotalAmount + TotalTax
        /// </summary>
        public decimal TotalPriceTax { get; set; }

        /// <summary>
        /// 发票备注
        /// 示例：
        /// 提单号、船名、航次、起运地、目的地等。
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 百望开票明细
        /// 注意：
        /// 当前流程中，Create VAT Invoice 已经生成本地 DISPLAY 行，
        /// Submit 时建议重新从 TTL_TRANSACTION_LINES 查询 DISPLAY 行组装百望明细，
        /// 不建议完全信任前端传入的 Details。
        /// </summary>
        public List<BaiwangInvoiceDetailInput> Details { get; set; } = new();
    }

    /// <summary>
    /// 销方开票信息
    /// </summary>
    public class SellerInvoiceInfo
    {
        /// <summary>
        /// 销方名称
        /// </summary>
        public string SellerName { get; set; }

        /// <summary>
        /// 销方税号
        /// 百望请求中的 taxNo 通常取该字段。
        /// </summary>
        public string SellerTaxNo { get; set; }

        /// <summary>
        /// 销方地址
        /// </summary>
        public string SellerAddress { get; set; }

        /// <summary>
        /// 销方电话
        /// </summary>
        public string SellerPhone { get; set; }

        /// <summary>
        /// 销方开户银行
        /// </summary>
        public string SellerBankName { get; set; }

        /// <summary>
        /// 销方银行账号
        /// </summary>
        public string SellerBankAccount { get; set; }
    }

    /// <summary>
    /// 购买方开票信息
    /// </summary>
    public class BuyerInvoiceInfo
    {
        /// <summary>
        /// 购买方名称
        /// </summary>
        public string BuyerName { get; set; }

        /// <summary>
        /// 购买方税号
        /// </summary>
        public string BuyerTaxNo { get; set; }

        /// <summary>
        /// 购买方地址
        /// </summary>
        public string BuyerAddress { get; set; }

        /// <summary>
        /// 购买方电话
        /// </summary>
        public string BuyerPhone { get; set; }

        /// <summary>
        /// 购买方开户银行
        /// </summary>
        public string BuyerBankName { get; set; }

        /// <summary>
        /// 购买方银行账号
        /// </summary>
        public string BuyerBankAccount { get; set; }
    }

    /// <summary>
    /// 百望发票明细行
    /// </summary>
    public class BaiwangInvoiceDetailInput
    {
        /// <summary>
        /// 商品/服务名称
        /// 对应 VAT 发票展示行项目名称：
        /// ttl_vat_item_name
        /// </summary>
        public string GoodsName { get; set; }

        /// <summary>
        /// 商品税收分类编码
        /// 如果没有维护，默认可传：
        /// 3040208000000000000
        /// </summary>
        public string GoodsCode { get; set; }

        /// <summary>
        /// 规格型号
        /// 对应：
        /// ttl_vat_spec_model
        /// </summary>
        public string SpecModel { get; set; }

        /// <summary>
        /// 单位
        /// 对应：
        /// ttl_vat_unit
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// 数量
        /// 对应：
        /// ttl_unit_qty
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// 单价，不含税
        /// 对应：
        /// ttl_unit_price
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 税率
        /// 示例：
        /// 如果系统存 6，表示 6%
        /// 提交百望时可能需要转换为 0.06，具体看百望接口要求。
        /// </summary>
        public decimal TaxRate { get; set; }

        /// <summary>
        /// 金额，不含税
        /// 对应：
        /// ttl_home_amount / ttl_ts_amount
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 税额
        /// 对应：
        /// ttl_vat_tax_amount
        /// </summary>
        public decimal TotalTax { get; set; }

        /// <summary>
        /// 价税合计
        /// = TotalPrice + TotalTax
        /// </summary>
        public decimal TotalPriceTax { get; set; }
    }

    #endregion

    public class BatchSubmitBaiwangInvoiceOutput
    {
        public string OrderNo { get; set; }

        public bool Success { get; set; }

        public string SerialNo { get; set; }

        public string ErrorMessage { get; set; }

        public BaiwangOutputInvoiceInvoiceOutput Result { get; set; }
    }
}
