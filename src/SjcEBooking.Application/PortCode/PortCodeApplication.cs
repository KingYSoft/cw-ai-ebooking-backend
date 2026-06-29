using SjcEBooking.Application.PortCode.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using Abp.Application.Services.Dto;
using Facade;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Runtime.Caching;
using Abp.Json;
using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Razor.Compilation;
using SjcEBooking.DomainService.Share.App;
using Dapper;

namespace SjcEBooking.Application.PortCode
{
  public class PortCodeApplication : SjcEBookingApplicationBase, IPortCodeApplication
  {
    private readonly IRlPortCodeRepository _rlPortCodeRepository;
    private readonly ICacheManager _cacheManager;
    private readonly IAppSqlServerRepository _appSqlServerRepository;

    public PortCodeApplication(IRlPortCodeRepository rlPortCodeRepository, ICacheManager cacheManager,
      IAppSqlServerRepository appSqlServerRepository)
    {
      _rlPortCodeRepository = rlPortCodeRepository;
      _cacheManager = cacheManager;
      _appSqlServerRepository = appSqlServerRepository;
    }
    public async Task<PortCodeQueryOptionsOutput> QueryOptions(PortCodeQueryOptionsInput input)
    {
      var output = new PortCodeQueryOptionsOutput();
      input ??= new PortCodeQueryOptionsInput();
      if (string.IsNullOrWhiteSpace(input.query))
      {
        return output;
      }
      var cache = _cacheManager.GetCache<string, List<RlPortCodeDtoOutput>>("PortCodeApplication:QueryOptions");
      var cacheKey = input.ToJsonString().ToMd5();
      cache.DefaultSlidingExpireTime = TimeSpan.FromMinutes(10);
      var list = await cache.GetAsync(cacheKey, async () =>
      {
        input.query = input.query.Trim().ToUpper();
        var whereIf = string.Empty;
        var dp = new Dapper.DynamicParameters();
        var orderBy = "ORDER BY t.rl_code ASC";
        if (!string.IsNullOrWhiteSpace(input.query))
        {
          whereIf += " AND (t.rl_country_code LIKE @query OR t.rl_port_name LIKE @query OR t.rl_code LIKE @query OR c.[desc] LIKE @query ) ";
          orderBy = "ORDER BY (CASE WHEN t.rl_code = LTRIM(RTRIM(@rl_code)) THEN 0 ELSE 1 END) ASC";
          dp.Add("query", "%" + input.query + "%");
          dp.Add("rl_code", input.query);
        }
        var list = await _appSqlServerRepository.QueryAsync<RlPortCodeDtoOutput>($@"
SELECT
	top 100 t.id,
    t.pk,
    t.rl_code,
    t.rl_country_code,
    t.rl_iata,
    t.rl_is_active,
    t.rl_port_name + (CASE WHEN c.[desc] IS NOT NULL THEN ', '+ c.[desc] ELSE '' END) AS rl_port_name
FROM
	[dbo].[rl_port_code] t 
    LEFT JOIN [dbo].[country] c ON c.code = t.rl_country_code AND c.is_active = 1
WHERE
	1 = 1 
    AND t.rl_is_active = 1
    AND (t.rl_has_airport = 1 OR t.rl_has_seaport = 1)
	{whereIf}
{orderBy}
", dp);
        return list.AsList();
      });
      if (list.Count == 0)
      {
        cache.Remove(cacheKey);
      }
      output.list = list;
      return output;
    }
    //         public async Task<PagedResultDto<RlPortCodeDtoOutput>> QueryPage(PortCodeQueryInput input)
    //         {
    //             input ??= new PortCodeQueryInput();
    //             input.filters ??= new List<PortCodeQueryInputDto>();

    //             var query = _rlPortCodeRepository.GetAll().Where(x => x.rl_is_active == 1);

    //             foreach (var f in input.filters)
    //             {
    //                 if (string.IsNullOrWhiteSpace(f.val))
    //                     continue;

    //                 if (f.key == "rl_code")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.rl_code == f.val);
    //                     else if (f.op == "Not Equal")
    //                         query = query.Where(x => x.rl_code != f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.rl_code.Contains(f.val));
    //                     else if (f.op == "Not Contain")
    //                         query = query.Where(x => !x.rl_code.Contains(f.val));
    //                 }
    //                 if (f.key == "rl_port_name")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.rl_port_name == f.val);
    //                     else if (f.op == "Not Equal")
    //                         query = query.Where(x => x.rl_port_name != f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.rl_port_name.Contains(f.val));
    //                     else if (f.op == "Not Contain")
    //                         query = query.Where(x => !x.rl_port_name.Contains(f.val));
    //                 }
    //                 if (f.key == "rl_iata")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.rl_iata == f.val);
    //                     else if (f.op == "Not Equal")
    //                         query = query.Where(x => x.rl_iata != f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.rl_iata.Contains(f.val));
    //                     else if (f.op == "Not Contain")
    //                         query = query.Where(x => !x.rl_iata.Contains(f.val));
    //                 }
    //                 if (f.key == "rl_country_code")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.rl_country_code == f.val);
    //                     else if (f.op == "Not Equal")
    //                         query = query.Where(x => x.rl_country_code != f.val);
    //                     else if (f.op == "Contain")
    //                         query = query.Where(x => x.rl_country_code.Contains(f.val));
    //                     else if (f.op == "Not Contain")
    //                         query = query.Where(x => !x.rl_country_code.Contains(f.val));
    //                 }
    //                 if (f.key == "rl_has_airport")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.rl_has_airport.ToString() == f.val);
    //                     else if (f.op == "Not Equal")
    //                         query = query.Where(x => x.rl_has_airport.ToString() != f.val);
    //                 }
    //                 if (f.key == "rl_has_seaport")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.rl_has_seaport.ToString() == f.val);
    //                     else if (f.op == "Not Equal")
    //                         query = query.Where(x => x.rl_has_seaport.ToString() != f.val);
    //                 }
    //                 if (f.key == "rl_has_rail")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.rl_has_rail.ToString() == f.val);
    //                     else if (f.op == "Not Equal")
    //                         query = query.Where(x => x.rl_has_rail.ToString() != f.val);
    //                 }
    //                 if (f.key == "rl_has_terminal")
    //                 {
    //                     if (f.op == "Equal")
    //                         query = query.Where(x => x.rl_has_terminal.ToString() == f.val);
    //                     else if (f.op == "Not Equal")
    //                         query = query.Where(x => x.rl_has_terminal.ToString() != f.val);
    //                 }
    //             }

    //             var totalCount = await query.CountAsync();

    //             if (!string.IsNullOrWhiteSpace(input.Sorting) && input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
    //             {
    //                 query = query.OrderByDescending(x => x.Id);
    //             }
    //             else
    //             {
    //                 query = query.OrderBy(x => x.Id);
    //             }

    //             var items = query
    //                 .Skip(input.SkipCount)
    //                 .Take(input.MaxResultCount)
    //                 .ToList();

    //             var dtos = items.Select(x => ObjectMapper.Map<RlPortCodeDtoOutput>(x)).ToList();

    //             return new PagedResultDto<RlPortCodeDtoOutput>
    //             {
    //                 TotalCount = totalCount,
    //                 Items = dtos
    //             };
    //         }

    //         public async Task<RlPortCodeDtoOutput> Save(RlPortCodeCreateUpdateDtoInput input)
    //         {
    //             if (input.Id > 0)
    //             {
    //                 var entity = await _rlPortCodeRepository.GetAllReadonly()
    //                     .Where(x => x.Id == input.Id && x.rl_is_active == 1)
    //                     .FirstOrDefaultAsync();
    //                 if (entity == null)
    //                     throw new AppException(L("RecordNotFound"));

    //                 entity.rl_is_active = input.rl_is_active;
    //                 entity.rl_code = input.rl_code;
    //                 entity.rl_port_name = input.rl_port_name;
    //                 entity.rl_iata = input.rl_iata;
    //                 entity.rl_has_airport = input.rl_has_airport;
    //                 entity.rl_has_seaport = input.rl_has_seaport;
    //                 entity.rl_has_rail = input.rl_has_rail;
    //                 entity.rl_has_terminal = input.rl_has_terminal;
    //                 entity.rl_country_code = input.rl_country_code;

    //                 await _rlPortCodeRepository.UpdateAsync(entity);
    //                 return ObjectMapper.Map<RlPortCodeDtoOutput>(entity);
    //             }

    //             input.Id = 0;
    //             input.pk = null;
    //             input.rl_is_active = 1;
    //             var newEntity = ObjectMapper.Map<RL_PORT_CODE>(input);
    //             newEntity.Id = await _rlPortCodeRepository.InsertAndGetIdAsync(newEntity);
    //             return ObjectMapper.Map<RlPortCodeDtoOutput>(newEntity);
    //         }

    //         public async Task Delete(long id)
    //         {
    //             var entity = await _rlPortCodeRepository.FirstOrDefaultAsync(x => x.Id == id && x.rl_is_active == 1);
    //             if (entity == null)
    //                 throw new AppException(L("RecordNotFound"));

    //             entity.rl_is_active = 0;
    //             await _rlPortCodeRepository.UpdateAsync(entity);
    //         }
  }
}
