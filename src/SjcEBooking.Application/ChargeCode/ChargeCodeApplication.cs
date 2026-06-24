// using SjcEBooking.Application.ChargeCode.Dto;
// using SjcEBooking.Application.Common;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using Abp.Application.Services.Dto;
// using Facade;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using SjcEBooking.Application.Po.Dto;
// using Microsoft.EntityFrameworkCore;

// namespace SjcEBooking.Application.ChargeCode
// {
//     public class ChargeCodeApplication : SjcEBookingApplicationBase, IChargeCodeApplication
//     {
//         private readonly IDicChargeCodeRepository _chargeCodeRepository;

//         public ChargeCodeApplication(IDicChargeCodeRepository chargeCodeRepository)
//         {
//             _chargeCodeRepository = chargeCodeRepository;
//         }

//         public async Task<PagedResultDto<DicChargeCodeDtoOutput>> QueryPage(ChargeCodeQueryInput input)
//         {
//             input ??= new ChargeCodeQueryInput();

//             var query = _chargeCodeRepository.GetAll()
//                 .Where(x => x.is_active == 1)
//                 .ApplyFilters(input.filters, new HashSet<string>
//                 {
//                     "code", "description", "language_description", "type"
//                 });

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

//             var dtos = items.Select(x => ObjectMapper.Map<DicChargeCodeDtoOutput>(x)).ToList();

//             return new PagedResultDto<DicChargeCodeDtoOutput>
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         public async Task<DicChargeCodeDtoOutput> Save(ChargeCodeSaveInput input)
//         {
//             if (string.IsNullOrWhiteSpace(input.code))
//             {
//                 throw new AppException(L("ChargeCodeNotNull"));
//             }

//             if (input.Id > 0)
//             {
//                 // update
//                 var entity = await _chargeCodeRepository.FirstOrDefaultAsync(x => x.Id == input.Id && x.is_active == 1);
//                 if (entity == null)
//                     throw new AppException(L("RecordNotFound"));

//                 if (!entity.code.Equals(input.code, StringComparison.OrdinalIgnoreCase))
//                 {
//                     var existing = await _chargeCodeRepository.GetAllReadonly()
//                         .Where(x => x.code == input.code && x.is_active == 1)
//                         .FirstOrDefaultAsync();
//                     if (existing != null)
//                         throw new AppException(L("CodeAlreadyExists"));
//                 }

//                 entity.code = input.code;
//                 entity.description = input.description;
//                 entity.language_description = input.language_description;
//                 entity.type = input.type;
//                 entity.margin = input.margin;
//                 entity.tax = input.tax;
//                 entity.with_hoilding = input.with_hoilding;
//                 entity.calculator = input.calculator;
//                 entity.print_sequence = input.print_sequence;

//                 await _chargeCodeRepository.UpdateAsync(entity);
//                 return ObjectMapper.Map<DicChargeCodeDtoOutput>(entity);
//             }
//             else
//             {
//                 // create
//                 var existing = await _chargeCodeRepository.GetAllReadonly()
//                     .Where(x => x.code == input.code && x.is_active == 1)
//                     .FirstOrDefaultAsync();
//                 if (existing != null)
//                     throw new AppException(L("CodeAlreadyExists"));

//                 input.Id = 0;
//                 input.pk = null;
//                 input.is_active = 1;
//                 var entity = ObjectMapper.Map<DIC_CHARGE_CODE>(input);
//                 entity.Id = await _chargeCodeRepository.InsertAndGetIdAsync(entity);
//                 return ObjectMapper.Map<DicChargeCodeDtoOutput>(entity);
//             }
//         }

//         public async Task Delete(string pk)
//         {
//             var entity = await _chargeCodeRepository.FirstOrDefaultAsync(x => x.pk == pk && x.is_active == 1);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             entity.is_active = 0;
//             await _chargeCodeRepository.UpdateAsync(entity);
//         }

//         public async Task<List<ChargeCodeOptionOutput>> Options(string query)
//         {
//             var q = _chargeCodeRepository.GetAll().Where(x => x.is_active == 1);

//             if (!string.IsNullOrWhiteSpace(query))
//             {
//                 var keyword = query.Trim();
//                 q = q.Where(x => x.code.Contains(keyword) || x.description.Contains(keyword));
//             }

//             return await q
//                 .OrderBy(x => x.code)
//                 .Take(500)
//                 .Select(x => new ChargeCodeOptionOutput
//                 {
//                     id = x.Id,
//                     pk = x.pk,
//                     code = x.code,
//                     description = x.description,
//                 }).ToListAsync();
//         }
//     }
// }
