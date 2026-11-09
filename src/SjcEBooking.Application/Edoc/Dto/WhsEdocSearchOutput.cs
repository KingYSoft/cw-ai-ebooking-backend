using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace Sjc.Application.Edoc.Dto
{
    /// <summary>
    /// 仓储订单电子文档查询结果。
    /// </summary>
    public class WhsEdocSearchOutput
    {
        /// <summary>
        /// 电子文档列表。
        /// </summary>
        public List<WhsEDocsDtoOutput> list { get; set; } = new List<WhsEDocsDtoOutput>();
    }
}
