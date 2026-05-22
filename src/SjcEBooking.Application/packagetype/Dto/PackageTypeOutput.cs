using System;

namespace SjcEBooking.Application.PackageType.Dto
{
    /// <summary>
    /// 包装类型输出 DTO
    /// </summary>
    public class PackageTypeOutput
    {
        public string pk { get; set; }
        public string code { get; set; }
        public int is_active { get; set; }
        public string desc { get; set; }
        public DateTime? creation_time { get; set; }
        public long? creator_user_id { get; set; }
        public string creator_user_name { get; set; }
        public DateTime? last_modification_time { get; set; }
        public long? last_modifier_user_id { get; set; }
    }
}
