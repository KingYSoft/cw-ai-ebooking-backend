using Abp.Application.Services.Dto;
using SjcEBooking.Application.Logs.Dto;
using SjcEBooking.Application.Po.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Logs
{
    public interface ILogsApplication : ISjcEBookingApplicationBase
    {


        /// <summary>
        /// 分页查询日志行
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        // Task<PagedResultDto<LogsDtoOutput>> PageLogs(LogsPageQueryInput input);
        Task<PagedResultDto<QueryAuditLogOutpuDto>> QueryAuditLog(LogsQueryAuditLogInput input);
        Task<LogsQueryEntityLogOutput> QueryEntityLog(LogsQueryEntityLogInput input);

    }
}
