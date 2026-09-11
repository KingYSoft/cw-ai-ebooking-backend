
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Runtime.Caching;
using Dapper;
using SjcEBooking.DomainService.AppCombobox.Cache;
using SjcEBooking.DomainService.AppCombobox.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.App;

namespace SjcEBooking.DomainService.AppCombobox
{
  public class AppComboboxService : SjcEBookingDomainServiceBase, IAppComboboxService
  {


    private readonly IAppSqlServerRepository _appSqlServerRepository;
    private readonly IRepositoryService _repositoryService;
    private readonly ICacheManager _cacheManager;
    public AppComboboxService(IAppSqlServerRepository appSqlServerRepository,
    IRepositoryService repositoryService, ICacheManager cacheManager
    )
    {
      _appSqlServerRepository = appSqlServerRepository;
      _repositoryService = repositoryService;
      _cacheManager = cacheManager;
    }

    public async Task<AppComboboxConfigDto> ComboboxConfig()
    {
      var cache = _cacheManager.GetAppComboboxConfigCache();
      cache.DefaultSlidingExpireTime = TimeSpan.FromMinutes(5);
      var cacheKey = $"QueryComboboxConfig_{AbpSession.UserId ?? 0}@2";
      return await cache.GetAsync(cacheKey, async () =>
      {
        var output = new AppComboboxConfigDto();
        using (var multi = await _appSqlServerRepository.QueryMultipleAsync($@"
SELECT t.*
FROM PACKAGE_TYPE t
WHERE t.is_active = 1
ORDER BY t.Id ASC;

SELECT t.*
FROM currency t
WHERE t.is_active = 1
ORDER BY t.Id ASC;

SELECT
  t.Id,
  t.pk,
  t.code,
  t.name
FROM
  sys_dept t
  INNER JOIN ebooking_sys_user_warehouse s ON s.warehouse_pk = t.pk
  INNER JOIN ebooking_sys_user u ON u.pk = s.user_pk
WHERE
  1 = 1
  AND u.id = @user_id
", new { user_id = AbpSession.UserId ?? 0 }))
        {
          var _list1 = await multi.ReadAsync<AppComboboxConfigDetailDto>();
          var _list2 = await multi.ReadAsync<AppComboboxConfigDetailDto>();
          var _list3 = await multi.ReadAsync<AppComboboxConfigUserWarehouseDto>();

          output.packageTypes = _list1.AsList();
          output.currency = _list2.AsList();
          output.userWarehouse = _list3.AsList();
        }
        var sss = new string[] { "AIR", "SEA", "ROA", "COU", "RAI" };
        for (var i = 0; i < sss.Length; i++)
        {
          output.transportMode.Add(new AppComboboxConfigDetailDto
          {
            Id = i + 1,
            code = sss[i],
            desc = sss[i]
          });
        }
        var ggg = new string[] { "FCL", "LCL", "LSE", };
        for (var i = 0; i < ggg.Length; i++)
        {
          output.containerMode.Add(new AppComboboxConfigDetailDto
          {
            Id = i + 1,
            code = ggg[i],
            desc = ggg[i]
          });
        }
        var www = new string[] { "KG", "LB", };
        for (var i = 0; i < www.Length; i++)
        {
          output.weightUnit.Add(new AppComboboxConfigDetailDto
          {
            Id = i + 1,
            code = www[i],
            desc = www[i]
          });
        }
        var ccc = new string[] { "M3", };
        for (var i = 0; i < ccc.Length; i++)
        {
          output.cbmUnit.Add(new AppComboboxConfigDetailDto
          {
            Id = i + 1,
            code = ccc[i],
            desc = ccc[i]
          });
        }

        var cttt = new string[] { "20GP", "40GP", "40HC", "45GP" };
        for (var i = 0; i < cttt.Length; i++)
        {
          output.containerType.Add(new AppComboboxConfigDetailDto
          {
            Id = i + 1,
            code = cttt[i],
            desc = cttt[i]
          });
        }
        var inco = new string[] { "CFR", "CIF", "CIP", "CPT", "EXW", "FAS", "FOB", "DAP", "DPU", "DDP" };
        for (var i = 0; i < inco.Length; i++)
        {
          output.incoTerm.Add(new AppComboboxConfigDetailDto
          {
            Id = i + 1,
            code = inco[i],
            desc = inco[i]
          });
        }
        var ress = new string[] { "OBO", "OBR", "TLX", "SWB", "EBL", };
        for (var i = 0; i < ress.Length; i++)
        {
          output.releaseType.Add(new AppComboboxConfigDetailDto
          {
            Id = i + 1,
            code = ress[i],
            desc = ress[i]
          });
        }
        var fresss = new string[] { "PP", "CC" };
        for (var i = 0; i < fresss.Length; i++)
        {
          output.freightTerms.Add(new AppComboboxConfigDetailDto
          {
            Id = i + 1,
            code = fresss[i],
            desc = fresss[i]
          });
        }
        var oo = new List<(string code, string company_pk, string branch_pk, string dept_pk)>();
        // HKG = HKHKG
        oo.Add(new("HKHKG", "0DDB7738-E143-4433-BA1B-5E139D06890F", "650A11BD-EFFB-41EE-9BAB-654E8E0B9AEE", "650A11BD-EFFB-41EE-9BAB-654E8E0B9AEE"));
        //SHA = CNSGH / CNPVG / CNTAC / CNNHN 
        oo.Add(new("CNSGH", "2624B33B-9753-49F6-B5AE-3DFA37155DE1", "20935AE8-2232-4590-9A79-287E9337874C", "20935AE8-2232-4590-9A79-287E9337874C"));
        oo.Add(new("CNPVG", "2624B33B-9753-49F6-B5AE-3DFA37155DE1", "20935AE8-2232-4590-9A79-287E9337874C", "20935AE8-2232-4590-9A79-287E9337874C"));
        oo.Add(new("CNTAC", "2624B33B-9753-49F6-B5AE-3DFA37155DE1", "20935AE8-2232-4590-9A79-287E9337874C", "20935AE8-2232-4590-9A79-287E9337874C"));
        oo.Add(new("CNNHN", "2624B33B-9753-49F6-B5AE-3DFA37155DE1", "20935AE8-2232-4590-9A79-287E9337874C", "20935AE8-2232-4590-9A79-287E9337874C"));
        // NGB = CNNBG / CNNBO
        oo.Add(new("CNNBG", "44101175-597B-459E-ACA2-5CC7D28F30EA", "0AEB10A8-4EE7-45DD-A126-C925FD513C22", "0AEB10A8-4EE7-45DD-A126-C925FD513C22"));
        oo.Add(new("CNNBO", "44101175-597B-459E-ACA2-5CC7D28F30EA", "0AEB10A8-4EE7-45DD-A126-C925FD513C22", "0AEB10A8-4EE7-45DD-A126-C925FD513C22"));
        // QDO = CNQDG / CNDAL / CNTXG
        oo.Add(new("CNQDG", "8A5CF5B5-1D8A-4E78-8BE2-929CAC8A07FC", "E4C212D4-A18C-4BE2-AA67-CD15D3DAE5A0", "E4C212D4-A18C-4BE2-AA67-CD15D3DAE5A0"));
        oo.Add(new("CNDAL", "8A5CF5B5-1D8A-4E78-8BE2-929CAC8A07FC", "E4C212D4-A18C-4BE2-AA67-CD15D3DAE5A0", "E4C212D4-A18C-4BE2-AA67-CD15D3DAE5A0"));
        oo.Add(new("CNTXG", "8A5CF5B5-1D8A-4E78-8BE2-929CAC8A07FC", "E4C212D4-A18C-4BE2-AA67-CD15D3DAE5A0", "E4C212D4-A18C-4BE2-AA67-CD15D3DAE5A0"));
        // SZX = CNYTN / CNNSA / CNSHK / CNSNZ / CNSZN / CNGZG / CNJMN
        oo.Add(new("CNYTN", "AE8781C4-FB57-4345-9034-BCE8857786D2", "93056504-83D7-4430-B2CD-9E5C7DF21D24", "93056504-83D7-4430-B2CD-9E5C7DF21D24"));
        oo.Add(new("CNNSA", "AE8781C4-FB57-4345-9034-BCE8857786D2", "93056504-83D7-4430-B2CD-9E5C7DF21D24", "93056504-83D7-4430-B2CD-9E5C7DF21D24"));
        oo.Add(new("CNSHK", "AE8781C4-FB57-4345-9034-BCE8857786D2", "93056504-83D7-4430-B2CD-9E5C7DF21D24", "93056504-83D7-4430-B2CD-9E5C7DF21D24"));
        oo.Add(new("CNSNZ", "AE8781C4-FB57-4345-9034-BCE8857786D2", "93056504-83D7-4430-B2CD-9E5C7DF21D24", "93056504-83D7-4430-B2CD-9E5C7DF21D24"));
        oo.Add(new("CNSZN", "AE8781C4-FB57-4345-9034-BCE8857786D2", "93056504-83D7-4430-B2CD-9E5C7DF21D24", "93056504-83D7-4430-B2CD-9E5C7DF21D24"));
        oo.Add(new("CNGZG", "AE8781C4-FB57-4345-9034-BCE8857786D2", "93056504-83D7-4430-B2CD-9E5C7DF21D24", "93056504-83D7-4430-B2CD-9E5C7DF21D24"));
        oo.Add(new("CNJMN", "AE8781C4-FB57-4345-9034-BCE8857786D2", "93056504-83D7-4430-B2CD-9E5C7DF21D24", "93056504-83D7-4430-B2CD-9E5C7DF21D24"));
        //XMN = CNXAM / CNFZH
        oo.Add(new("CNXAM", "6461C5E3-D04C-4B9A-982F-8D9E4A9C68BA", "215FFD0F-7FCD-47A2-A364-DD76963CC22E", "215FFD0F-7FCD-47A2-A364-DD76963CC22E"));
        oo.Add(new("CNFZH", "6461C5E3-D04C-4B9A-982F-8D9E4A9C68BA", "215FFD0F-7FCD-47A2-A364-DD76963CC22E", "215FFD0F-7FCD-47A2-A364-DD76963CC22E"));

        var originTypes = await _appSqlServerRepository.QueryAsync<AppComboboxConfigOriginTypeDto>(@"
SELECT
	top 100 t.id,
    t.pk,
    t.rl_code,
    t.rl_country_code,
    t.rl_iata,
    t.rl_is_active,
    t.rl_port_name + (CASE WHEN c.[desc] IS NOT NULL AND c.[desc] != t.rl_port_name THEN ', ' + c.[desc] ELSE '' END) AS rl_port_name
FROM
	[dbo].[rl_port_code] t 
    LEFT JOIN [dbo].[country] c ON c.code = t.rl_country_code AND c.is_active = 1
WHERE
	1 = 1 
    AND t.rl_is_active = 1
    AND (t.rl_has_airport = 1 OR t.rl_has_seaport = 1)
    AND t.rl_code IN @rl_code
ORDER BY t.rl_code ASC
", new { rl_code = oo.Select(x => x.code).ToArray() });

        foreach (var os in originTypes)
        {
          os.dept_pk = oo.FirstOrDefault(x => x.code == os.rl_code).dept_pk;
        }
        output.originTypes = originTypes.AsList();
        return output;
      });
    }
  }
}