using System;

namespace SjcEBooking.Application.ServiceLevel.Dto
{
    /// <summary>
    /// 服务等级更新输入 DTO
    /// </summary>
    public class ServiceLevelUpdateInput
    {
        public string pk { get; set; }
        public string code { get; set; }
        public int is_active { get; set; }
        public string desc { get; set; }
    }
}
