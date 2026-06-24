// using SjcEBooking.Application.PortCode.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using Abp.Application.Services.Dto;
// using Facade;
// using Microsoft.EntityFrameworkCore;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.PortCode
// {
//     public class PortCodeApplication : SjcEBookingApplicationBase, IPortCodeApplication
//     {
//         private readonly IRlPortCodeRepository _rlPortCodeRepository;

//         public PortCodeApplication(IRlPortCodeRepository rlPortCodeRepository)
//         {
//             _rlPortCodeRepository = rlPortCodeRepository;
//         }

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
//     }
// }
