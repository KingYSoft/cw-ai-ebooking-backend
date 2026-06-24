// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.PackageType.Dto;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using Abp.Application.Services.Dto;
// using Facade;
// using Microsoft.EntityFrameworkCore;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Abp.Runtime.Caching;
// using SjcEBooking.Application.PackageType.Cache;
// using Abp.Json;
// using Abp.Extensions;
// using SjcEBooking.DomainService.Share.App;
// using Dapper;

// namespace SjcEBooking.Application.PackageType
// {
//     public class PackageTypeApplication : SjcEBookingApplicationBase, IPackageTypeApplication
//     {
//         private readonly IPackageTypeRepository _packageTypeRepository;
//         private readonly ICacheManager _cacheManager;
//         private readonly IAppSqlServerRepository _appSqlServerRepository;

//         public PackageTypeApplication(IPackageTypeRepository packageTypeRepository,
//             ICacheManager cacheManager,
//             IAppSqlServerRepository appSqlServerRepository)
//         {
//             _packageTypeRepository = packageTypeRepository;
//             _cacheManager = cacheManager;
//             _appSqlServerRepository = appSqlServerRepository;
//         }

//         public async Task<PagedResultDto<PackageTypeDtoOutput>> QueryPage(PackageTypeQueryInput input)
//         {
//             input ??= new PackageTypeQueryInput();
//             input.filters ??= new List<PackageTypeQueryInputDto>();

//             var query = _packageTypeRepository.GetAll().Where(x => x.is_active == 1);

//             foreach (var f in input.filters)
//             {
//                 if (string.IsNullOrWhiteSpace(f.val))
//                     continue;

//                 if (f.key == "code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.code.Contains(f.val));
//                 }

//                 if (f.key == "desc")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.desc == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.desc != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.desc.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.desc.Contains(f.val));
//                 }

//                 if (f.key == "is_active")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.is_active.ToString() == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.is_active.ToString() != f.val);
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

//             var dtos = items.Select(x => ObjectMapper.Map<PackageTypeDtoOutput>(x)).ToList();

//             return new PagedResultDto<PackageTypeDtoOutput>
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         public async Task<PackageTypeDtoOutput> Save(PackageTypeCreateUpdateDtoInput input)
//         {
//             if (input.Id > 0)
//             {
//                 var entity = await _packageTypeRepository
//                     .FirstOrDefaultAsync(x => x.Id == input.Id && x.is_active == 1);
//                 if (entity == null)
//                     throw new AppException(L("RecordNotFound"));

//                 if (!entity.code.Equals(input.code, StringComparison.OrdinalIgnoreCase))
//                 {
//                     var duplicate = await _packageTypeRepository.GetAllReadonly()
//                         .Where(x => x.Id != input.Id && x.is_active == 1 && x.code == input.code)
//                         .FirstOrDefaultAsync();
//                     if (duplicate != null)
//                         throw new AppException(L("CodeAlreadyExists"));
//                 }

//                 ObjectMapper.Map(input, entity);
//                 await _packageTypeRepository.UpdateAsync(entity);
//                 return ObjectMapper.Map<PackageTypeDtoOutput>(entity);
//             }

//             var existing = await _packageTypeRepository.GetAllReadonly()
//                 .Where(x => x.is_active == 1 && x.code == input.code)
//                 .FirstOrDefaultAsync();
//             if (existing != null)
//                 throw new AppException(L("CodeAlreadyExists"));

//             input.Id = 0;
//             input.pk = null;
//             input.is_active = 1;

//             var newEntity = ObjectMapper.Map<PACKAGE_TYPE>(input);
//             newEntity.Id = await _packageTypeRepository.InsertAndGetIdAsync(newEntity);
//             return ObjectMapper.Map<PackageTypeDtoOutput>(newEntity);
//         }

//         public async Task Delete(long id)
//         {
//             var entity = await _packageTypeRepository.FirstOrDefaultAsync(x => x.Id == id && x.is_active == 1);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             entity.is_active = 0;
//             await _packageTypeRepository.UpdateAsync(entity);
//         }

//         public async Task<PackageTypeQueryListOutput> QueryList(PackageTypeQueryListInput input)
//         {
//             input ??= new PackageTypeQueryListInput();

//             var cache = _cacheManager.GetPackageTypeQueryListCache();
//             var cacheKey = input.ToJsonString().ToMd5();
//             var output = await cache.GetAsync(cacheKey, async () =>
//             {
//                 var result = new PackageTypeQueryListOutput();
//                 var dp = new Dapper.DynamicParameters();
//                 var whereIf = string.Empty;
//                 var orderBy = "ORDER BY t.code ASC";
//                 if (!string.IsNullOrWhiteSpace(input.query))
//                 {
//                     whereIf += " AND (t.code LIKE @query OR t.[desc] LIKE @query) ";
//                     dp.Add("query", $"%{input.query}%");

//                     orderBy = @"ORDER BY (CASE WHEN t.code = @queryCode THEN 1 ELSE 0 END) DESC, t.code ASC";
//                     dp.Add("queryCode", input.query);
//                 }
//                 else
//                 {
//                     // 常用
//                     var queryArr = new string[] { "CTN", "BAG", "CNT", "BAG", "PLT", "PKG", "KGG" };
//                     whereIf += " AND t.code in @queryArr ";
//                     dp.Add("queryArr", queryArr);
//                 }
//                 var list = await _appSqlServerRepository.QueryAsync<PackageTypeDtoOutput>(@$"
// SELECT t.*
// FROM PACKAGE_TYPE t
// WHERE t.is_active = 1
// {whereIf}
// {orderBy};
// ", dp);
//                 result.list = list.AsList();
//                 return result;
//             });
//             if (output.list.Count == 0)
//             {
//                 cache.Remove(cacheKey);
//             }
//             return output;
//         }
//     }
// }
