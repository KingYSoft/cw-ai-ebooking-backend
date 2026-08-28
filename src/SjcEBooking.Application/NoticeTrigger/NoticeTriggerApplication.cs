// using Abp.Application.Services.Dto;
// using Abp.ObjectMapping;
// using AutoMapper.Internal.Mappers;
// using Facade;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.NoticeTrigger.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Shipment.Dto;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using SjcEBooking.SqlServer.EntityFrameworkCore.Repositories;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Runtime.Intrinsics.Arm;
// using System.Text;
// using System.Threading.Tasks;
// using static Castle.MicroKernel.ModelBuilder.Descriptors.InterceptorDescriptor;

// namespace SjcEBooking.Application.NoticeTrigger
// {
//     public class NoticeTriggerApplication : SjcEBookingApplicationBase, INoticeTriggerApplication
//     {
//         private readonly IConfNoticeTriggerRepository _confNoticeTriggerRepository;
//         private readonly IAppSqlServerRepository _appSqlServerRepository;


//         public NoticeTriggerApplication(
//             IConfNoticeTriggerRepository rlPortCodeRepository,
//             IAppSqlServerRepository appSqlServerRepository
//             )
//         {
//             _appSqlServerRepository = appSqlServerRepository;
//             _confNoticeTriggerRepository = rlPortCodeRepository;
//         }

//         public async Task<PagedResultDto<ConfNoticeTriggerDtoOutput>> QueryPage(NoticeTriggerQueryInput input)
//         {
//             input ??= new NoticeTriggerQueryInput();
//             input.filters ??= new List<NoticeTriggerQueryInputDto>();

//             var query = _confNoticeTriggerRepository.GetAll();
//             foreach (var f in input.filters)
//             {
//                 if (string.IsNullOrWhiteSpace(f.val))
//                     continue;
//                 if (f.key == "trigger_code")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.trigger_code == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.trigger_code != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.trigger_code.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.trigger_code.Contains(f.val));
//                 }
//                 if (f.key == "trigger_desc")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.trigger_desc == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.trigger_desc != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.trigger_desc.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.trigger_desc.Contains(f.val));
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
//             .ToList();

//             var dtos = items.Select(x => ObjectMapper.Map<ConfNoticeTriggerDtoOutput>(x)).ToList();
//             return new PagedResultDto<ConfNoticeTriggerDtoOutput>
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         public async Task<ConfNoticeTriggerDtoOutput> Save(ConfNoticeTriggerCreateUpdateDtoInput input)
//         {
//             if (input.Id > 0)
//             {
//                 var entity = await _confNoticeTriggerRepository.GetAllReadonly()
//                     .Where(x => x.Id == input.Id && x.is_active == 1)
//                     .FirstOrDefaultAsync();
//                 if (entity == null)
//                     throw new AppException(L("RecordNotFound"));

//                 entity.is_active = input.is_active;
//                 entity.has_enable = input.has_enable;
//                 entity.trigger_code = input.trigger_code;
//                 entity.trigger_desc = input.trigger_desc;
//                 entity.trigger_type = input.trigger_type;
//                 entity.trigger_value = input.trigger_value;
//                 entity.rule_code = input.rule_code;
//                 entity.rule_text = input.rule_text;
//                 entity.is_send_message = input.is_send_message;
//                 entity.barnch_id = input.barnch_id;
//                 entity.user_id = input.user_id;
//                 entity.notice_subject = input.notice_subject;
//                 entity.content = input.content;
//                 entity.jump_url = input.jump_url;
//                 entity.notice_type = input.notice_type;

//                 await _confNoticeTriggerRepository.UpdateAsync(entity);
//                 return ObjectMapper.Map<ConfNoticeTriggerDtoOutput>(entity);
//             }

//             input.Id = 0;
//             input.pk = null;
//             input.is_active = 1;
//             var newEntity = ObjectMapper.Map<CONF_NOTICE_TRIGGER>(input);
//             newEntity.Id = await _confNoticeTriggerRepository.InsertAndGetIdAsync(newEntity);
//             return ObjectMapper.Map<ConfNoticeTriggerDtoOutput>(newEntity);
//         }

//         public async Task Delete(long id)
//         {
//             var entity = await _confNoticeTriggerRepository.FirstOrDefaultAsync(x => x.Id == id && x.is_active == 1);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             entity.is_active = 0;
//             await _confNoticeTriggerRepository.UpdateAsync(entity);
//         }

//         public async Task<NoticeTriggerDicOutput> GetTriggerDic()
//         {
//             var output = new NoticeTriggerDicOutput();
//             var dp = new Dapper.DynamicParameters();
//             var dic_notice_types = await _appSqlServerRepository.QueryAsync<DicNoticeTypeKindDtoOutput>(@"
// SELECT *
// FROM dic_notice_type_kind", dp);

//             var events = await _appSqlServerRepository.QueryAsync<DicEventCodeDtoOutput>(@"
// SELECT *
// FROM dic_event_code", dp);

//             output.events = events.ToList();
//             output.noticetypes = dic_notice_types.ToList();
//             return output;
//         }


//     }
// }
