using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace SjcEBooking.Application.Logs.Dto
{
    public class LogsQueryEntityLogOutput : PagedResultDto<LogsQueryEntityLogDto>
    {
    }
    public class LogsQueryEntityLogDto : EntityDto<long>
    {
        public string title { get; set; }
        public string change_content { get; set; }
        public DateTime change_time { get; set; }
        public string change_user { get; set; }
    }
}