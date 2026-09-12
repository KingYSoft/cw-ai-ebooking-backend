namespace SjcEBooking.Application.Edoc.Dto
{
    /// <summary>eBooking 文档上传输入。</summary>
    public class EdocSaveInput
    {
        /// <summary>业务类型；兼容历史 BKG，入库统一为 EBOOKING。</summary>
        public string parent_table { get; set; }

        /// <summary>eBooking 主键或业务单号。</summary>
        public string ref_no { get; set; }

        /// <summary>文档类型。</summary>
        public string file_type { get; set; }
    }
}
