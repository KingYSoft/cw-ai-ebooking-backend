// using SjcEBooking.Application.Currency.Dto;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using SjcEBooking.SqlServer.EntityFrameworkCore;
// using Abp.Application.Services.Dto;
// using Abp.EntityFrameworkCore;
// using AutoMapper;
// using Facade;
// using Facade.Core.Web;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using SjcEBooking.Application.Po.Dto;
// using Microsoft.EntityFrameworkCore;

// namespace SjcEBooking.Application.Currency
// {
//     public class CurrencyApplication : SjcEBookingApplicationBase, ICurrencyApplication
//     {
//         private readonly ICurrencyRepository _currencyRepository;
//         // private readonly IMapper _mapper;
//         // private readonly IDbContextProvider<SjcEBookingSqlServerDbContext> _dbContextProvider;

//         public CurrencyApplication(
//             ICurrencyRepository currencyRepository)
//         {
//             _currencyRepository = currencyRepository;
//         }

//         // private SjcEBookingSqlServerDbContext DbContext => _dbContextProvider.GetDbContext();
//         public async Task<PagedResultDto<CurrencyDtoOutput>> QueryPage(CurrencyQueryInput input)
//         {
//             input ??= new CurrencyQueryInput();
//             input.filters ??= new List<CurrencyQueryInputDto>();
//             var query = _currencyRepository.GetAll().Where(x => x.is_active == 1);

//             foreach (var f in input.filters)
//             {
//                 if (!string.IsNullOrWhiteSpace(f.val))
//                 {
//                     if (f.key == "code")
//                     {
//                         if (f.op == "Equal")
//                             query = query.Where(x => x.code == f.val);
//                         else if (f.op == "Not Equal")
//                             query = query.Where(x => x.code != f.val);
//                         else if (f.op == "Contain")
//                             query = query.Where(x => x.code.Contains(f.val));
//                         else if (f.op == "Not Contain")
//                             query = query.Where(x => !x.code.Contains(f.val));
//                     }
//                     if (f.key == "desc")
//                     {
//                         if (f.op == "Equal")
//                             query = query.Where(x => x.desc == f.val);
//                         else if (f.op == "Not Equal")
//                             query = query.Where(x => x.desc != f.val);
//                         else if (f.op == "Contain")
//                             query = query.Where(x => x.desc.Contains(f.val));
//                         else if (f.op == "Not Contain")
//                             query = query.Where(x => !x.desc.Contains(f.val));
//                     }
//                 }

//                 // if (input.is_active.HasValue)
//                 // {
//                 //     query = query.Where(x => x.is_active == input.is_active.Value);
//                 // }

//                 // if (input.is_system.HasValue)
//                 // {
//                 //     query = query.Where(x => x.is_system == input.is_system.Value);
//                 // }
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

//             var dtos = items.Select(x => ObjectMapper.Map<CurrencyDtoOutput>(x)).ToList();

//             return new PagedResultDto<CurrencyDtoOutput>
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         /// <summary>
//         /// 创建或更新
//         /// </summary>
//         public async Task<CurrencyDtoOutput> Save(CurrencySaveInput input)
//         {
//             if (string.IsNullOrWhiteSpace(input.code))
//             {
//                 throw new AppException(L("CurrencyCodeNotNull"));
//             }
//             if (input.Id > 0)
//             {
//                 // update
//                 var entity = await _currencyRepository
//                     .FirstOrDefaultAsync(x => x.Id == input.Id && x.is_active == 1);

//                 if (entity == null)
//                     throw new AppException(L("RecordNotFound"));

//                 if (!entity.code.Equals(input.code, StringComparison.OrdinalIgnoreCase))
//                 {
//                     var existing = await _currencyRepository.GetAllReadonly()
//                             .Where(x => x.code == input.code && x.is_active == 1)
//                             .FirstOrDefaultAsync();
//                     if (existing != null)
//                         throw new AppException(L("CodeAlreadyExists"));
//                 }
//                 ObjectMapper.Map(input, entity);
//                 await _currencyRepository.UpdateAsync(entity);
//                 return ObjectMapper.Map<CurrencyDtoOutput>(entity);
//             }
//             else
//             {
//                 // create
//                 var existing = await _currencyRepository.GetAllReadonly()
//                     .Where(x => x.code == input.code && x.is_active == 1).FirstOrDefaultAsync();
//                 if (existing != null)
//                     throw new AppException(L("CodeAlreadyExists"));

//                 input.Id = 0;
//                 input.pk = null;
//                 input.is_active = 1;
//                 var entity = ObjectMapper.Map<CURRENCY>(input);
//                 entity.Id = await _currencyRepository.InsertAndGetIdAsync(entity);
//                 return ObjectMapper.Map<CurrencyDtoOutput>(entity);
//             }

//         }

//         public async Task Delete(long id)
//         {
//             var entity = await _currencyRepository.FirstOrDefaultAsync(x => x.Id == id && x.is_active == 1);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             entity.is_active = 0;
//             await _currencyRepository.UpdateAsync(entity);
//         }

//         public async Task<List<CurrencyOptionOutput>> Options(string query)
//         {
//             var q = _currencyRepository.GetAll().Where(x => x.is_active == 1);

//             if (!string.IsNullOrWhiteSpace(query))
//             {
//                 var keyword = query.Trim();
//                 q = q.Where(x => x.code.Contains(keyword) || x.desc.Contains(keyword));
//             }

//             return await q
//                 .OrderBy(x => x.code)
//                 .Take(500)
//                 .Select(x => new CurrencyOptionOutput
//                 {
//                     id = x.Id,
//                     pk = x.pk,
//                     code = x.code,
//                     desc = x.desc,
//                 }).ToListAsync();
//         }
//     }
// }

