using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Abp.Configuration;
using Abp.Domain.Repositories;
using Abp.EntityHistory;
using Abp.Timing;
using Abp.Timing.Timezone;
using Dapper;
using Facade;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Logs.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.App;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Logs
{
    public class LogsApplication : SjcEBookingApplicationBase, ILogsApplication
    {
        private readonly IRepositoryService _repositoryService;
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        private readonly ISettingManager _settingManager;
        private readonly IRepository<EntityChangeSet, long> _changeSetRepository;
        public LogsApplication(IRepositoryService repositoryService,
            IAppSqlServerRepository appSqlServerRepository,
            ISettingManager settingManager,
            IRepository<EntityChangeSet, long> changeSetRepository)
        {
            _repositoryService = repositoryService;
            _appSqlServerRepository = appSqlServerRepository;
            _settingManager = settingManager;
            _changeSetRepository = changeSetRepository;
        }

        // public async Task<PagedResultDto<LogsDtoOutput>> PageLogs(LogsPageQueryInput input)
        // {
        //     //根据pk、type 查询logs信息
        //     var query = _repositoryService.JobLogsRepository.GetAll()
        //         .Where(x => x.related_key == input.related_key &&
        //                 x.parent_table == input.parent_table);

        //     var totalCount = await query.CountAsync();

        //     //logs排序
        //     var items = query
        //         .OrderByDescending(x => x.event_time)
        //         .Skip(input.SkipCount)
        //         .Take(input.MaxResultCount)
        //         .ToList();

        //     var logItems = new List<LogsDtoOutput>();
        //     foreach (var item in items)
        //     {
        //         LogsDtoOutput logs = new LogsDtoOutput();
        //         logs.pk = item.pk;
        //         logs.parent_table = item.parent_table;
        //         logs.related_key = item.related_key;
        //         logs.event_code = item.event_code;
        //         logs.event_name = item.event_name;
        //         logs.event_time = item.event_time;
        //         logs.posted_time = item.posted_time;
        //         logs.reference = item.reference;
        //         logs.event_details = item.event_details;
        //         logItems.Add(logs);
        //     }

        //     //查询日志创建用户
        //     var userQuery = _repositoryService.SysUserRepository.GetAll().ToList();
        //     foreach (var log in items)
        //     {
        //         var user = userQuery.Where(i => i.Id == log.CreatorUserId).FirstOrDefault();
        //         var item = logItems.Where(i => i.pk == log.pk).FirstOrDefault();
        //         if (user != null)
        //         {
        //             item.created_by = user.full_name;
        //         }
        //     }

        //     return new PagedResultDto<LogsDtoOutput>(totalCount, logItems);
        // }

        private string QueryAuditLogBuildWhere(List<LogsQueryAuditLogFilterInput> filters, Dapper.DynamicParameters dp)
        {
            var parts = new List<string>();

            Func<string, string> MapOp = (op) =>
            {
                return op switch
                {
                    "=" => "=",
                    ">" => ">",
                    "<" => "<",
                    ">=" => ">=",
                    "<=" => "<=",
                    "Contain" => "LIKE",
                    "Not Contain" => "NOT LIKE",
                    _ => "="
                };
            };

            foreach (var item in filters)
            {
                if (string.IsNullOrWhiteSpace(item.key))
                {
                    continue;
                }
                if (item.key == "id")
                {
                    if (!long.TryParse(item.val, out var _))
                    {
                        throw new AppException("input parmas incorrect.");
                    }
                }
                if (item.op == "between")
                {
                    if (!string.IsNullOrWhiteSpace(item.start))
                    {
                        var paramNameStart = $"@p{dp.ParameterNames.Count()}";
                        parts.Add($" AND t.{item.key} >= {paramNameStart} ");
                        var p_start = TimezoneHelper.ConvertTimeToUtcByIanaTimeZoneId(
                                DateTime.Parse(item.start), _settingManager.GetSettingValue(TimingSettingNames.TimeZone));
                        dp.Add(paramNameStart, p_start);
                    }
                    if (!string.IsNullOrWhiteSpace(item.end))
                    {
                        var paramNameEnd = $"@p{dp.ParameterNames.Count()}";
                        parts.Add($" AND t.{item.key} < {paramNameEnd} ");
                        var p_end = TimezoneHelper.ConvertTimeToUtcByIanaTimeZoneId(
                                DateTime.Parse(item.end).AddDays(1), _settingManager.GetSettingValue(TimingSettingNames.TimeZone));
                        dp.Add(paramNameEnd, p_end);
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(item.val))
                    {
                        continue;
                    }
                    var val = item.val.Trim();
                    var paramName = $"@p{dp.ParameterNames.Count()}";
                    var isContain = item.op == "Contain" || item.op == "Not Contain";
                    parts.Add($" AND t.{item.key} {MapOp(item.op)} {paramName} ");
                    dp.Add(paramName, isContain ? $"%{val}%" : val);
                }
            }

            return string.Join(" ", parts);
        }

        public async Task<PagedResultDto<QueryAuditLogOutpuDto>> QueryAuditLog(LogsQueryAuditLogInput input)
        {
            // query = AuditLogQueryFilterHelper.Apply(query, input);
            var dp = new Dapper.DynamicParameters();
            var whereIf = string.Empty;
            whereIf += QueryAuditLogBuildWhere(input.filters, dp);
            whereIf += " AND t.tenantId = @tenantId";
            dp.Add("tenantId", AbpSession.TenantId ?? 0);
            var sql = @$"
SELECT t.*
FROM AUDIT_LOG t
where 1 = 1
    {whereIf}
";
            var orderBy = @"ORDER BY t.id desc";
            var totalSql = @$"
SELECT COUNT(*)
FROM AUDIT_LOG t
where 1 = 1
    {whereIf}
";
            var pageSql = @$"
{sql}
{orderBy}
OFFSET @skipCount ROWS FETCH NEXT @takeCount ROWS ONLY
";
            dp.Add("skipCount", input.SkipCount);
            dp.Add("takeCount", input.MaxResultCount);
            var total = 0;
            var list = new List<QueryAuditLogOutpuDto>();
            using (var multi = await _appSqlServerRepository.QueryMultipleAsync($@"
{totalSql};
{pageSql}             
", dp))
            {
                var _total = await multi.ReadFirstAsync<int>();
                var _list = await multi.ReadAsync<QueryAuditLogOutpuDto>();

                total = _total;
                list = _list.AsList();
            }
            return new PagedResultDto<QueryAuditLogOutpuDto>(total, list);
        }

        public async Task<LogsQueryEntityLogOutput> QueryEntityLog(LogsQueryEntityLogInput input)
        {
            var query = _changeSetRepository.GetAll();
            if (DateTime.TryParse(input.start_date, out var _start_date))
            {
                var p_start = TimezoneHelper.ConvertTimeToUtcByIanaTimeZoneId(_start_date,
                    _settingManager.GetSettingValue(TimingSettingNames.TimeZone));
                query = query.Where(a => a.CreationTime >= p_start);
            }
            if (DateTime.TryParse(input.end_date, out var _end_date))
            {
                var p_end = TimezoneHelper.ConvertTimeToUtcByIanaTimeZoneId(_end_date.AddDays(1),
                    _settingManager.GetSettingValue(TimingSettingNames.TimeZone));
                query = query.Where(a => a.CreationTime < p_end);
            }
            if (!string.IsNullOrWhiteSpace(input.entity_name))
            {
                query = query.Where(a => a.EntityChanges.Any(x => !string.IsNullOrWhiteSpace(x.EntityTypeFullName)
                    && x.EntityTypeFullName.Contains(input.entity_name)));
            }
            query = query.Where(a => a.EntityChanges.Any(x => x.EntityId == input.entity_id));

            var totalCount = await query.CountAsync();

            query = query.OrderByDescending(x => x.Id);
            var items = query
                        .Include(x => x.EntityChanges)
                        .ThenInclude(a => a.PropertyChanges)
                        .Skip(input.SkipCount)
                        .Take(input.MaxResultCount)
                        .ToList();
            var userIds = items.Where(a => a.UserId.HasValue).Select(a => a.UserId.Value).Distinct();
            var users = new List<EbookingSysUserDtoOutput>();
            if (items.Count > 0)
            {
                users = _repositoryService.EbookingSysUserRepository.GetAllReadonly()
                     .Where(a => userIds.Any(x => x == a.Id))
                     .Select(x => new EbookingSysUserDtoOutput
                     {
                         Id = x.Id,
                         full_name = x.full_name,
                         short_code = x.short_code,
                         login_name = x.login_name,
                         email_address = x.email_address,
                     })
                     .ToList();
            }
            var list = new List<LogsQueryEntityLogDto>();
            foreach (var ii in items)
            {
                var sb = new StringBuilder();
                var title = string.Empty;
                foreach (var eee in ii.EntityChanges)
                {
                    var sss = string.Empty;
                    if (eee.EntityTypeFullName.Contains("BKG_BOOKING"))
                    {
                        sss = "Booking";
                    }
                    if (eee.EntityTypeFullName.Contains("CON_CONSOL"))
                    {
                        sss = "Consolidation";
                    }
                    else if (eee.EntityTypeFullName.Contains("SHP_SHIPMENT"))
                    {
                        sss = "Shipment";
                    }
                    title = $"{eee.ChangeType} {sss}, Id: {eee.EntityId}";
                    foreach (var pp in eee.PropertyChanges)
                    {
                        sb.AppendLine($"{pp.PropertyName}, old value: {pp.OriginalValue}, new value: {pp.NewValue}");
                    }
                }
                var dto = new LogsQueryEntityLogDto
                {
                    Id = ii.Id,
                    title = title,
                    change_content = sb.ToString(),
                    change_time = ii.CreationTime,
                };
                if (ii.UserId.HasValue)
                {
                    var dd = users.FirstOrDefault(x => x.Id == ii.UserId.Value);
                    dto.change_user = !string.IsNullOrWhiteSpace(dd?.short_code)
                           ? dd?.short_code
                           : (!string.IsNullOrWhiteSpace(dd?.full_name)
                               ? dd?.full_name : dd?.login_name);
                }
                list.Add(dto);
            }
            return new LogsQueryEntityLogOutput()
            {
                Items = list,
                TotalCount = totalCount
            };
        }
    }
}
