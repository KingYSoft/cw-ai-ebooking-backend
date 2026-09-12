using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Edoc.Dto
{
    /// <summary>eBooking 文档列表输出。</summary>
    public class EdocTblOutput
    {
        /// <summary>文档列表。</summary>
        public List<JobEDocsDtoOutput> list { get; set; } = new List<JobEDocsDtoOutput>();
    }
}
