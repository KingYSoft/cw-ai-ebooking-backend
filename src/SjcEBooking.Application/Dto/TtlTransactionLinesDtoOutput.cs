

namespace SjcEBooking.Application.Po.Dto
{
    public partial class TtlTransactionLinesDtoOutput
    {
        public string branch_code { get; set; }
        public string branch_name { get; set; }

        /// <summary>
        /// 来自 TTL_TEMP_LINES 的 unit
        /// </summary>
        public string ttl_unit { get; set; }
    }
}