using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Billing.Dto
{
    /// <summary>
    /// Transaction Header 分页查询输出
    /// </summary>
    public class TransactionHeaderQueryOutput : PagedResultDto<TransactionHeaderDto>
    {
    }

    /// <summary>
    /// Transaction Header 单条记录 DTO
    /// </summary>
    public class TransactionHeaderDto : EntityDto<long>
    {
        public string pk { get; set; }
        public string tth_consolidated_invoice_ref { get; set; }
        public string tth_job_number { get; set; }
        public string tth_ledger { get; set; }
        public string tth_type { get; set; }
        public string tth_sub_type { get; set; }
        public string tth_number { get; set; }
        public string tth_reference { get; set; }
        public string tth_desc { get; set; }
        public string tth_invoice_date { get; set; }
        public string tth_due_date { get; set; }
        public decimal? tth_invoice_amount { get; set; }
        public decimal? tth_gst_amount { get; set; }
        public decimal? tth_withholding_tax { get; set; }
        public decimal? tth_ts_total { get; set; }
        public decimal? tth_home_total { get; set; }
        public string tth_ts_currency { get; set; }
        public decimal? tth_exchange_rate { get; set; }
        public string tth_post_date { get; set; }
        public string tth_tax_invoice_number { get; set; }
        public int tth_is_cancelled { get; set; }
        public decimal? tth_outstanding_amount { get; set; }
        public decimal? tth_ts_outstanding_amount { get; set; }
        public string tth_fully_paid_date { get; set; }
        public string tth_match_status { get; set; }
        public string tth_billing_party { get; set; }
        public string tth_branch { get; set; }
        public string tth_company { get; set; }
        public string tth_department { get; set; }
        public string tth_create_branch { get; set; }
        public string tth_create_department { get; set; }
        public decimal? tth_home_invoice_amount { get; set; }
        public string tth_invoice_currency { get; set; }
        public decimal? tth_invoice_exchange { get; set; }

        /// <summary>
        /// 分支名称（关联 SYS_BRANCH）
        /// </summary>
        public string branch_name { get; set; }

    }
}
