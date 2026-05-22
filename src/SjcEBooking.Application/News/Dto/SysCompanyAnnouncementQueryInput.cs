using Abp.Application.Services.Dto;
using SjcEBooking.Application.NoticeTrigger.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.News.Dto
{
    public class SysCompanyAnnouncementQueryInput : PagedAndSortedResultRequestDto
    {
        public List<SysCompanyAnnouncementQueryDto> filters { get; set; } = new List<SysCompanyAnnouncementQueryDto>();
    }

    public class SysCompanyAnnouncementQueryDto
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
    }
}
