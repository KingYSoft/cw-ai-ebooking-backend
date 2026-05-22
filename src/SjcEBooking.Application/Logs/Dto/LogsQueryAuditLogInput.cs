using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Logs.Dto
{
    public class LogsQueryAuditLogInput : PagedAndSortedResultRequestDto
    {
        public List<LogsQueryAuditLogFilterInput> filters { get; set; } = new List<LogsQueryAuditLogFilterInput>();
    }

    public class LogsQueryAuditLogFilterInput
    {
        public string key { get; set; }
        public string op { get; set; }
        public string val { get; set; }
        public string start { get; set; }
        public string end { get; set; }
    }
}
