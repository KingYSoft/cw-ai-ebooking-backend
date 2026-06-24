using Abp.Application.Services.Dto;
using Abp.Auditing;
using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.Logs;
using SjcEBooking.Application.Logs.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.PoManagement.Dto;
using SjcEBooking.Web.Core.Controllers;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    [DisableAuditing]
    [Route("api/logs")]
    public class LogsController : SjcEBookingControllerBase
    {
        private readonly ILogsApplication _logsApplication;

        public LogsController(ILogsApplication logsApplication)
        {
            _logsApplication = logsApplication;
        }

        // /// <summary>
        // /// 搜索Logs列表（分页）
        // /// </summary>
        // /// <returns></returns>
        // [HttpPost]
        // [Route("search")]
        // public async Task<JsonResponse<PagedResultDto<LogsDtoOutput>>> Search([FromBody] LogsPageQueryInput input)
        // {
        //     var result = await _logsApplication.PageLogs(input);
        //     return new JsonResponse<PagedResultDto<LogsDtoOutput>>(result);
        // }

        [HttpPost]
        [Route("query-audit-log")]
        public async Task<JsonResponse<PagedResultDto<QueryAuditLogOutpuDto>>> QueryAuditLog([FromBody] LogsQueryAuditLogInput input)
        {
            return new JsonResponse<PagedResultDto<QueryAuditLogOutpuDto>>()
            {
                Data = await _logsApplication.QueryAuditLog(input)
            };
        }

        [Route("query-entity-log")]
        [HttpGet]
        public async Task<JsonResponse<LogsQueryEntityLogOutput>> QueryEntityLog([FromQuery] LogsQueryEntityLogInput input)
        {
            return new JsonResponse<LogsQueryEntityLogOutput>()
            {
                Data = await _logsApplication.QueryEntityLog(input)
            };
        }
    }
}
