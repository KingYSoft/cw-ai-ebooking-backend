using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Logs.Dto
{
    public class LogsQueryEntityLogInput : PagedAndSortedResultRequestDto
    {
        public string entity_name { get; set; }
        public string entity_id { get; set; }

        public string start_date { get; set; }
        public string end_date { get; set; }
    }
}