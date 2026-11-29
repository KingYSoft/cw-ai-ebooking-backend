
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    /// 百望 发票状态
    /// </summary>
    public class BAIWANG_INVOICE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 0=not cancelled, 1= cancelled
        /// </summary>
        public int is_cancelled { get; set; }

        /// <summary>
        /// 百望开票流水号 
        /// 百望系统生成的开票请求/处理流水号，用于后续查询、追踪
        /// </summary>
        [MaxLength(200)]
        public string serial_no { get; set; }

        /// <summary>
        /// 订单号/开票订单号
        /// 我们传给百望的开票订单号，通常对应本地发票号或业务单号
        /// </summary>
        [MaxLength(200)]
        public string order_no { get; set; }
        /// <summary>
        /// 业务订单号
        /// 业务侧单号，例如JobNo、委托单号、业务主单号
        /// </summary>
        [MaxLength(200)]
        public string biz_order_no { get; set; }
        /// <summary>
        /// 发票号码
        /// 税局/百望返回的正式发票号码
        /// </summary>
        [MaxLength(200)]
        public string invoice_no { get; set; }
        /// <summary>
        /// 数电票号码
        /// 数字化电子发票号码，数电票场景下通常等同于正式发票号码
        /// </summary>
        [MaxLength(200)]
        public string digit_invoice_no { get; set; }
        /// <summary>
        /// 开票状态编码
        /// 百望返回的状态代码，例如01表示开票完成
        /// </summary>
        [MaxLength(200)]
        public string status { get; set; }
        /// <summary>
        /// 开票状态描述
        /// 状态中文说明，例如“开票完成”
        /// </summary>
        [MaxLength(1000)]
        public string status_message { get; set; }
        /// <summary>
        /// 开票时间
        /// 发票实际开具成功的时间
        /// </summary>
        [MaxLength(200)]
        public string invoice_time { get; set; }
        /// <summary>
        /// 价税合计金额
        /// 发票总金额，包含不含税金额和税额
        /// </summary>
        [MaxLength(200)]
        public string invoice_total_price_tax { get; set; }
        /// <summary>
        /// 购买方名称
        /// 发票抬头/客户名称
        /// </summary>
        [MaxLength(1000)]
        public string buyer_name { get; set; }
        /// <summary>
        /// 销售方名称
        /// 销方企业名称，也就是我们开票主体
        /// </summary>
        [MaxLength(1000)]
        public string seller_name { get; set; }
        /// <summary>
        /// 销售方税号
        /// 百望返回里的taxNo通常是销方税号
        /// </summary>
        [MaxLength(200)]
        public string tax_no { get; set; }
        /// <summary>
        /// 发票PDF文件地址
        /// 百望返回的电子发票PDF 下载链接
        /// </summary>
        [MaxLength(1000)]
        public string pdf_url { get; set; }

        /// <summary>
        /// 发票交付短链接
        /// 可用于交付给客户查看或下载发票的短链接
        /// </summary>
        [MaxLength(200)]
        public string deliver_short_url { get; set; }

        /// <summary>
        /// 业务关联字段-- 关联原业务主单   
        /// </summary>
        [MaxLength(200)]
        public string tth_pk { get; set; }

        [MaxLength(200)]
        public string branch_pk { get; set; }
        [MaxLength(200)]
        public string company_pk { get; set; }

        [MaxLength(200)]
        public string department_pk { get; set; }
        /// <summary>
        /// 状态字段
        /// Draft / Submitting / Invoiced / Failed / RedStamped
        /// </summary>
        [MaxLength(200)]
        public string vat_status { get; set; }
        /// <summary>
        /// 是否红票
        /// </summary> 
        public int is_red_invoice { get; set; }
        /// <summary>
        /// 原蓝票 serial_no
        /// </summary>
        [MaxLength(200)]
        public string origin_serial_no { get; set; }
        /// <summary>
        /// 百望错误码
        /// </summary>
        [MaxLength(200)]
        public string error_code { get; set; }
        /// <summary>
        /// 百望错误信息
        /// </summary>
        [Column(TypeName = "ntext")]
        public string error_message { get; set; }
        /// <summary>
        /// 提交时间
        /// </summary>
        public DateTime? submit_time { get; set; }
        /// <summary>
        /// 开票成功时间
        /// </summary>
        public DateTime? success_time { get; set; }
        /// <summary>
        /// 红冲时间
        /// </summary>
        public DateTime? red_time { get; set; }
        /// <summary>
        /// 购买方税号
        /// </summary>
        [MaxLength(200)]
        public string buyer_tax_no { get; set; }
        /// <summary>
        /// 销方税号
        /// </summary>
        [MaxLength(200)]
        public string seller_tax_no { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [Column(TypeName = "ntext")]
        public string remark { get; set; }

        [MaxLength(200)]
        public string create_user { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }

        /// <summary>
        /// 红票流水号/红冲流水号
        /// </summary>
        [MaxLength(200)]
        public string red_serial_no { get; set; }
        /// <summary>
        /// 红冲订单号
        /// </summary>
        [MaxLength(200)]
        public string red_order_no { get; set; }
        /// <summary>
        /// 红票发票号
        /// </summary>
        [MaxLength(200)]
        public string red_invoice_no { get; set; }
        /// <summary>
        /// 红票数电票号
        /// </summary>
        [MaxLength(200)]
        public string red_digit_invoice_no { get; set; }
        /// <summary>
        /// 红冲回调状态
        /// </summary>
        [MaxLength(200)]
        public string red_status { get; set; }
        /// <summary>
        /// 红冲回调状态信息
        /// </summary>
        [MaxLength(1000)]
        public string red_status_message { get; set; }
        /// <summary>
        /// 红票开票时间
        /// </summary>
        public DateTime? red_invoice_time { get; set; }
        /// <summary>
        /// 红票价税合计
        /// </summary>
        [Precision(18, 5)]
        public decimal? red_invoice_total_price_tax { get; set; }
        /// <summary>
        /// 红票PDF
        /// </summary>
        [MaxLength(200)]
        public string red_pdf_url { get; set; }
        /// <summary>
        /// 红票交付短链
        /// </summary>
        [MaxLength(200)]
        public string red_deliver_short_url { get; set; }
        /// <summary>
        /// 运输工具种类
        /// </summary>
        [MaxLength(200)]
        public string inv_transport_type { get; set; }
        /// <summary>
        /// 运送工具牌号
        /// </summary>
        [MaxLength(200)]
        public string inv_transport_no { get; set; }
        /// <summary>
        /// 起始地
        /// </summary>
        [MaxLength(200)]
        public string inv_start_place { get; set; }
        /// <summary>
        /// 到达地
        /// </summary>
        [MaxLength(200)]
        public string inv_end_place { get; set; }
        /// <summary>
        /// 货物名称
        /// </summary>
        [MaxLength(200)]
        public string inv_goods_name { get; set; }
        /// <summary>
        /// 是否是运输发票
        /// 1=是
        /// </summary>
        public int is_transport_inv { get; set; }
        /// <summary>
        /// source type
        /// </summary>
        [MaxLength(200)]
        public string source_type { get; set; }
        /// <summary>
        /// 内部流水号
        /// </summary>
        [MaxLength(200)]
        public string baiwang_consolidated_invoice_ref { get; set; }
    }
}
