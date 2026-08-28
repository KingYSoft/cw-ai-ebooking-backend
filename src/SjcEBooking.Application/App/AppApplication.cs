using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Runtime.Caching;
using Dapper;
using SjcEBooking.Application.App.Cache;
using SjcEBooking.Application.App.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.App;

namespace SjcEBooking.Application.App
{
    public class AppApplication : SjcEBookingApplicationBase, IAppApplication
    {
        private readonly IAppSqlServerRepository _appSqlServerRepository;
        private readonly IRepositoryService _repositoryService;
        private readonly ICacheManager _cacheManager;
        public AppApplication(IAppSqlServerRepository appSqlServerRepository,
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
            var output = await cache.GetAsync(cacheKey, async () =>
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

                return output;
            });
            return output;
        }
    }
}
