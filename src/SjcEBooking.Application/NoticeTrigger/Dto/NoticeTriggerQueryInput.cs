using Abp.Application.Services.Dto;
using SjcEBooking.Application.PortCode.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.NoticeTrigger.Dto
{
    public class  NoticeTriggerQueryInput: PagedAndSortedResultRequestDto
    {
        public List<NoticeTriggerQueryInputDto> filters { get; set; } = new List<NoticeTriggerQueryInputDto>();
    }

    public class NoticeTriggerQueryInputDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }
}
