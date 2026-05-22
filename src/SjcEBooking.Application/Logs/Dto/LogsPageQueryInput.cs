using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Logs.Dto
{
    public class LogsPageQueryInput : PagedAndSortedResultRequestDto
    {
        public string parent_table { get; set; }

        public string related_key {  get; set; }
    }
}
