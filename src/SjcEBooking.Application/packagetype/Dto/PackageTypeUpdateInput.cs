using System;

namespace SjcEBooking.Application.PackageType.Dto
{
    /// <summary>
    /// 包装类型更新输入 DTO
    /// </summary>
    public class PackageTypeUpdateInput
    {
        public string pk { get; set; }
        public string code { get; set; }
        public int is_active { get; set; }
        public string desc { get; set; }
    }
}
