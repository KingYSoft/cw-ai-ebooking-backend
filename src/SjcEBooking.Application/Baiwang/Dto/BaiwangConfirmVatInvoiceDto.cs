using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Baiwang.Dto
{
    #region create vat invoice
    public class CreateVatInvoiceInput
    {
        /// <summary>
        /// 原业务发票号（对应 TTH_TRANSACTION_HEADER.tth_number）
        /// </summary>
        public string InvoiceNo { get; set; }

        /// <summary>
        /// VAT 发票号
        /// 默认可与 InvoiceNo 一致
        /// 最终会保存到：
        /// TTH_TRANSACTION_HEADER.tth_tax_invoice_number
        /// TTL_TRANSACTION_LINES.ttl_vat_invoice_no
        /// </summary>
        public string VatInvoiceNo { get; set; }

        /// <summary>
        /// 开票日期
        /// </summary>
        public string InvoiceDate { get; set; }

        /// <summary>
        /// 开票备注
        /// </summary>
        public string InvoiceRemark { get; set; }

        /// <summary>
        /// VAT 发票展示行
        /// 前端合并/拆分后的最终开票数据
        /// </summary>
        public List<CreateVatInvoiceLineInput> Lines { get; set; }
    }
    public class CreateVatInvoiceLineInput
    {
        /// <summary>
        /// 来源原始业务行 pk 集合
        /// 对应 TTL_TRANSACTION_LINES.pk
        ///
        /// 不合并：
        /// 一条 DISPLAY 行对应一个 SOURCE 行
        ///
        /// 合并：
        /// 一条 DISPLAY 行对应多个 SOURCE 行
        ///
        /// 示例：
        /// ["pk1"]
        /// ["pk1","pk2","pk3"]
        /// </summary>
        public List<string> SourceLinePks { get; set; }

        /// <summary>
        /// 发票项目名称
        /// 示例：
        /// *物流辅助服务*装卸费
        /// </summary>
        public string VatItemName { get; set; }

        /// <summary>
        /// 规格型号
        /// </summary>
        public string VatSpecModel { get; set; }

        /// <summary>
        /// 单位
        /// 示例：
        /// 票 / 次 / 项 / KG
        /// </summary>
        public string VatUnit { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public decimal Qty { get; set; }

        /// <summary>
        /// 单价（不含税）
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// 金额（不含税）
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 税率
        /// 示例：
        /// 6 = 6%
        /// 1 = 1%
        /// </summary>
        public decimal? VatTaxRate { get; set; }

        /// <summary>
        /// 税额
        /// </summary>
        public decimal? VatTaxAmount { get; set; }
    }
    #endregion

    #region query vat invoice

    /// <summary>
    /// 查询 VAT Invoice 草稿数据
    /// 用于：
    /// 1. Create VAT Invoice 后回显
    /// 2. Submit 百望前预览
    /// 3. 查询本地 VAT 开票草稿数据
    /// </summary>
    public class QueryVatInvoiceDraftInput
    {
        /// <summary>
        /// TTH_TRANSACTION_HEADER.Id
        /// 主键 Id
        /// </summary>
        public long? Id { get; set; }
        public string ShpPk { get; set; }
        /// <summary>
        /// TTH_TRANSACTION_HEADER.pk
        /// GUID 主键
        /// </summary>
        public string Pk { get; set; }

        /// <summary>
        /// 合并发票号
        /// 对应：
        /// TTH_TRANSACTION_HEADER.tth_consolidated_invoice_ref
        /// </summary>
        public string ConsolidatedInvoiceRef { get; set; }

        /// <summary>
        /// Job Number
        /// 对应：
        /// TTH_TRANSACTION_HEADER.tth_job_number
        /// </summary>
        public string JobNumber { get; set; }

        /// <summary>
        /// 总账类型
        /// 示例：
        /// AR / AP
        /// </summary>
        public string Ledger { get; set; }

        /// <summary>
        /// 单据类型
        /// 示例：
        /// INV
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 单据子类型
        /// </summary>
        public string SubType { get; set; }

        /// <summary>
        /// 原业务发票号
        /// 对应：
        /// TTH_TRANSACTION_HEADER.tth_number
        /// </summary>
        public string Number { get; set; }
    }

    public class ViewCreatedVatInvoiceLinesInput
    {
        /// <summary>
        /// 原业务发票号
        /// 对应 TTH_TRANSACTION_HEADER.tth_number
        /// </summary>
        public string InvoiceNo { get; set; }

        /// <summary>
        /// 合并发票号
        /// 对应 TTH_TRANSACTION_HEADER.tth_consolidated_invoice_ref
        /// AP 查询时使用
        /// </summary>
        public string ConsolidatedInvoiceRef { get; set; }
    }
    /// <summary>
    /// VAT Invoice 草稿查询结果
    /// </summary>
    public class QueryVatInvoiceDraftOutput
    {
        /// <summary>
        /// 原业务发票号
        /// 对应：
        /// TTH_TRANSACTION_HEADER.tth_number
        /// </summary>
        public string InvoiceNo { get; set; }

        /// <summary>
        /// VAT 发票号
        /// 对应：
        /// TTH_TRANSACTION_HEADER.tth_tax_invoice_number
        /// </summary>
        public string VatInvoiceNo { get; set; }

        /// <summary>
        /// VAT 发票状态
        /// Draft      = 草稿
        /// Submitting = 提交中
        /// Invoiced   = 已开票
        /// Failed     = 开票失败
        /// RedStamped = 已红冲
        /// </summary>
        public string VatStatus { get; set; }

        /// <summary>
        /// 是否存在合并行
        /// 0 = 否
        /// 1 = 是
        /// </summary>
        public int VatHasMerge { get; set; }
        public string TthPk { get; set; }

        // 前端新增字段
        public string JobInvoiceNo { get; set; }

        public string TaxInvoiceNo { get; set; }

        public int CancelVoid { get; set; }

        public string BillingPartyLocalCompanyName { get; set; }

        public string InvoiceDate { get; set; }

        public string FullyPaidDate { get; set; }

        public string Currency { get; set; }

        public decimal? InvoiceAmt { get; set; }

        public string Status { get; set; }

        /// <summary>
        /// 销方信息
        /// </summary>
        public SellerInvoiceTitleDto Seller { get; set; }

        /// <summary>
        /// 购买方信息
        /// </summary>
        public BuyerInvoiceTitleDto Buyer { get; set; }

        /// <summary>
        /// 运输信息
        /// </summary>
        public InvoiceShipmentInfoDto Shipment { get; set; }

        /// <summary>
        /// 发票备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// VAT 发票展示行
        /// 对应：
        /// TTL_TRANSACTION_LINES 中
        /// ttl_vat_line_role = DISPLAY 的数据
        /// </summary>
        public List<QueryVatInvoiceDraftLineOutput> Lines { get; set; }

        public string TthSerialNo { get; set; }

        public string TthRedSerialNo { get; set; }

    }

    /// <summary>
    /// VAT 发票展示行
    /// </summary>
    public class QueryVatInvoiceDraftLineOutput
    {
        /// <summary>
        /// DISPLAY 行 pk
        /// 对应：
        /// TTL_TRANSACTION_LINES.pk
        /// </summary>
        public string Pk { get; set; }

        /// <summary>
        /// 合并组 GUID
        /// 用于关联：
        /// SOURCE 行 <-> DISPLAY 行
        /// </summary>
        public string MergeGroup { get; set; }

        /// <summary>
        /// 来源原始业务行 pk 列表
        /// 对应：
        /// ttl_vat_source_pks
        ///
        /// 示例：
        /// pk1
        /// pk1,pk2,pk3
        /// </summary>
        public string SourcePks { get; set; }

        /// <summary>
        /// 发票项目名称
        /// </summary>
        public string ItemName { get; set; }

        /// <summary>
        /// 规格型号
        /// </summary>
        public string SpecModel { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public decimal? Qty { get; set; }

        /// <summary>
        /// 单价（不含税）
        /// </summary>
        public decimal? UnitPrice { get; set; }

        /// <summary>
        /// 金额（不含税）
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// 税率
        /// 示例：
        /// 6 = 6%
        /// 1 = 1%
        /// </summary>
        public decimal? TaxRate { get; set; }

        /// <summary>
        /// 税额
        /// </summary>
        public decimal? TaxAmount { get; set; }

        /// <summary>
        /// 价税合计
        /// = Amount + TaxAmount
        /// </summary>
        public decimal? AmountWithTax { get; set; }
        public string VatStatus { get; set; }
    }

    #endregion
}
