using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.ServiceLevel.Dto;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using Abp.Application.Services.Dto;
using Facade;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.ServiceLevel
{
  public class ServiceLevelApplication : SjcEBookingApplicationBase, IServiceLevelApplication
  {
    private readonly IServiceLevelRepository _serviceLevelRepository;

    public ServiceLevelApplication(IServiceLevelRepository serviceLevelRepository)
    {
      _serviceLevelRepository = serviceLevelRepository;
    }

    //         public async Task<PagedResultDto<ServiceLevelDtoOutput>> QueryPage(ServiceLevelQueryInput input)
    //         {
    //             input ??= new ServiceLevelQueryInput();
    //             input.filters ??= new List<ServiceLevelQueryInputDto>();

    //             var query = _serviceLevelRepository.GetAll().Where(x => x.is_active == 1);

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

    //             var dtos = items.Select(x => ObjectMapper.Map<ServiceLevelDtoOutput>(x)).ToList();

    //             return new PagedResultDto<ServiceLevelDtoOutput>
    //             {
    //                 TotalCount = totalCount,
    //                 Items = dtos
    //             };
    //         }

    //         public async Task<ServiceLevelDtoOutput> Save(ServiceLevelCreateUpdateDtoInput input)
    //         {
    //             if (input.Id > 0)
    //             {
    //                 var entity = await _serviceLevelRepository.GetAllReadonly()
    //                     .Where(x => x.Id == input.Id && x.is_active == 1)
    //                     .FirstOrDefaultAsync();
    //                 if (entity == null)
    //                     throw new AppException(L("RecordNotFound"));

    //                 var duplicate = await _serviceLevelRepository.GetAllReadonly()
    //                     .Where(x => x.Id != input.Id && x.is_active == 1 && x.code == input.code)
    //                     .FirstOrDefaultAsync();
    //                 if (duplicate != null)
    //                     throw new AppException(L("CodeAlreadyExists"));

    //                 entity.code = input.code;
    //                 entity.desc = input.desc;
    //                 entity.is_active = input.is_active;

    //                 await _serviceLevelRepository.UpdateAsync(entity);
    //                 return ObjectMapper.Map<ServiceLevelDtoOutput>(entity);
    //             }

    //             var existing = await _serviceLevelRepository.GetAllReadonly()
    //                 .Where(x => x.is_active == 1 && x.code == input.code)
    //                 .FirstOrDefaultAsync();
    //             if (existing != null)
    //                 throw new AppException(L("CodeAlreadyExists"));

    //             input.Id = 0;
    //             input.pk = null;
    //             input.is_active = 1;

    //             var newEntity = ObjectMapper.Map<SERVICE_LEVEL>(input);
    //             newEntity.Id = await _serviceLevelRepository.InsertAndGetIdAsync(newEntity);
    //             return ObjectMapper.Map<ServiceLevelDtoOutput>(newEntity);
    //         }

    //         public async Task Delete(long id)
    //         {
    //             var entity = await _serviceLevelRepository.FirstOrDefaultAsync(x => x.Id == id && x.is_active == 1);
    //             if (entity == null)
    //                 throw new AppException(L("RecordNotFound"));

    //             entity.is_active = 0;
    //             await _serviceLevelRepository.UpdateAsync(entity);
    //         }

    public async Task<List<ServiceLevelOptionOutput>> Options(string query)
    {
      var q = _serviceLevelRepository.GetAll().Where(x => x.is_active == 1);

      if (!string.IsNullOrWhiteSpace(query))
      {
        var keyword = query.Trim();
        q = q.Where(x => x.code.Contains(keyword) || x.desc.Contains(keyword));
      }

      return await q
          .OrderBy(x => x.code)
          .Take(500)
          .Select(x => new ServiceLevelOptionOutput
          {
            id = x.Id,
            pk = x.pk,
            code = x.code,
            desc = x.desc,
          }).ToListAsync();
    }
  }
}
