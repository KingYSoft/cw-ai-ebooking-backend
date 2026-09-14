using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.AutoMapper;
using Abp.Domain.Uow;
using Facade;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Information;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using Org.BouncyCastle.Math.EC.Rfc7748;
using SjcEBooking.Application.Common;
using SjcEBooking.Application.PartyGroup.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Transactions;

namespace SjcEBooking.Application.PartyGroup
{
    ///<summary>独立业务组管理；不依赖历史 Party Role 逻辑。</summary>

    public class PartyGroupApplication : SjcEBookingApplicationBase, IPartyGroupApplication
    {
        private readonly IRepositoryService _repositoryService;

        ///<summary>初始化业务组管理。</summary>
        public PartyGroupApplication(IRepositoryService repositoryService)
        {
            _repositoryService = repositoryService;
        }

        ///<inheritdoc />
        public async Task<PagedResultDto<PartyGroupQueryPageOutput>> QueryPage(PartyGroupQueryInput input)
        {
            input ??= new();
            var query = _repositoryService.EbookingPartyGroupRepository.GetAllReadonly();
            query = query.ApplyFilters(input.filters, new HashSet<string>
            {
                "role_type",
                "is_active",
                "code",
                "description"
            });
            var list = from o in query
                       select new PartyGroupQueryPageOutput
                       {
                           Id = o.Id,
                           code = o.code,
                           description = o.description,
                           is_active = o.is_active,
                           pk = o.pk,
                           role_type = o.role_type,
                           create_user = o.create_user,
                           last_modify_user = o.last_modify_user,
                           org_count = (from oi in _repositoryService.EbookingPartyGroupOrgRepository.GetAllReadonly()
                                        where oi.group_pk == o.pk
                                        select oi).Count(),
                           link_count = (from oi in _repositoryService.EbookingPartyGroupLinkRepository.GetAllReadonly()
                                         where
                                            (oi.agent_group_pk == o.pk && o.role_type == "AGENT")
                                            || (oi.shipper_group_pk == o.pk && o.role_type == "SHIPPER")
                                            || (oi.consignee_group_pk == o.pk && o.role_type == "CONSIGNEE")
                                         select oi).Count(),
                       };

            var count = await list.CountAsync();
            list = list.OrderBy(x => x.code).ThenBy(x => x.Id)
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount);
            var rows = list.ToList();
            return new PagedResultDto<PartyGroupQueryPageOutput>(count, rows);


        }

        ///<inheritdoc />
        public async Task<PagedResultDto<PartyGroupQueryPageOutput>> QueryOptions(PartyGroupQueryOptionsInput input)
        {
            return await QueryPage(new PartyGroupQueryInput
            {
                MaxResultCount = input.MaxResultCount,
                SkipCount = input.SkipCount,
                Sorting = input.Sorting,
                filters = new List<Common.Dto.QueryFilterDto>
                 {
                     new Common.Dto.QueryFilterDto
                     {
                            key="code",
                            op="Contain",
                            val=input.query
                     },
                    new Common.Dto.QueryFilterDto
                    {
                            key="role_type",
                            op="=",
                            val=input.role_type
                    }
                 }
            });
        }

        ///<inheritdoc />
        public async Task<PartyGroupDetailOutput> Detail(string pk)
        {
            pk = NormalizeInput(pk);
            var entity = await _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                .FirstOrDefaultAsync(x => x.pk == pk);
            if (entity == null)
            {
                throw new AppException("Group not found.");
            }
            var output = ObjectMapper.Map<PartyGroupDetailOutput>(entity);
            var org_header_list =
                await _repositoryService.OrgHeaderRepository.GetAllReadonly()
                    .Where(a => _repositoryService.EbookingPartyGroupOrgRepository.GetAllReadonly()
                            .Any(x => x.group_pk == entity.pk && x.org_header_pk == a.pk)
                    )
                 .Select(x => new UserQueryOrgHeaderDto
                 {
                     Id = x.Id,
                     pk = x.pk,
                     org_code = x.org_code,
                     org_full_name = x.org_full_name
                 })
                 .OrderBy(x => x.org_code)
                 .ToListAsync();
            output.org_header_list = org_header_list;
            var links = new List<PartyGroupDetailGroupLink>();
            if (entity.role_type == "AGENT")
            {
                var aaa = from t in _repositoryService.EbookingPartyGroupLinkRepository.GetAllReadonly()
                              .Where(x => x.agent_group_pk == entity.pk)
                          join gg1 in _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                          on t.shipper_group_pk equals gg1.pk into shipperGroup
                          from shp in shipperGroup.DefaultIfEmpty()
                          join gg2 in _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                          on t.consignee_group_pk equals gg2.pk into consigneeGroup
                          from con in consigneeGroup.DefaultIfEmpty()
                          orderby t.Id ascending
                          select new PartyGroupDetailGroupLink
                          {
                              Id = t.Id,
                              pk = t.pk,
                              agent_group_name = entity.code,
                              agent_group_pk = t.agent_group_pk,
                              consignee_group_pk = t.consignee_group_pk,
                              consignee_group_name = con == null ? null : con.code,
                              shipper_group_pk = t.shipper_group_pk,
                              shipper_group_name = shp == null ? null : shp.code
                          };
                links = await aaa.ToListAsync();
            }
            else if (entity.role_type == "SHIPPER")
            {
                var aaa = from t in _repositoryService.EbookingPartyGroupLinkRepository.GetAllReadonly()
                              .Where(x => x.shipper_group_pk == entity.pk)
                          join gg1 in _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                          on t.agent_group_pk equals gg1.pk into agnetGroup
                          from agt in agnetGroup.DefaultIfEmpty()
                          join gg2 in _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                          on t.consignee_group_pk equals gg2.pk into consigneeGroup
                          from con in consigneeGroup.DefaultIfEmpty()
                          orderby t.Id ascending
                          select new PartyGroupDetailGroupLink
                          {
                              Id = t.Id,
                              pk = t.pk,
                              agent_group_name = agt == null ? null : agt.code,
                              agent_group_pk = t.agent_group_pk,
                              consignee_group_pk = t.consignee_group_pk,
                              consignee_group_name = con == null ? null : con.code,
                              shipper_group_pk = t.shipper_group_pk,
                              shipper_group_name = entity.code,
                          };
                links = await aaa.ToListAsync();
            }
            else if (entity.role_type == "CONSIGNEE")
            {
                var aaa = from t in _repositoryService.EbookingPartyGroupLinkRepository.GetAllReadonly()
                              .Where(x => x.consignee_group_pk == entity.pk)
                          join gg1 in _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                          on t.agent_group_pk equals gg1.pk into agnetGroup
                          from agt in agnetGroup.DefaultIfEmpty()
                          join gg2 in _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                          on t.shipper_group_pk equals gg2.pk into shipperGroup
                          from shp in shipperGroup.DefaultIfEmpty()
                          orderby t.Id ascending
                          select new PartyGroupDetailGroupLink
                          {
                              Id = t.Id,
                              pk = t.pk,
                              agent_group_name = agt == null ? null : agt.code,
                              agent_group_pk = t.agent_group_pk,
                              consignee_group_pk = t.consignee_group_pk,
                              consignee_group_name = entity.code,
                              shipper_group_pk = t.shipper_group_pk,
                              shipper_group_name = shp == null ? null : shp.code,
                          };
                links = await aaa.ToListAsync();
            }
            output.link_list = links;
            return output;
        }

        ///<inheritdoc />
        public async Task<EbookingPartyGroupDtoOutput> Save(PartyGroupSaveInput input)
        {
            input ??= new PartyGroupSaveInput();
            input.org_header_pks ??= new List<string>();
            input.link_list ??= new List<EbookingPartyGroupLinkCreateUpdateDtoInput>();
            if (input == null || input.Id < 0)
                throw new AppException("Invalid business group.");

            input.code = NormalizeInput(input.code)?.ToUpperInvariant();
            input.role_type = NormalizeInput(input.role_type)?.ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(input.code))
            {
                throw new AppException("Invalid group code");
            }
            if (string.IsNullOrWhiteSpace(input.role_type))
            {
                throw new AppException("Invalid group role");
            }
            var isNew = input.Id == 0;
            var group = new EBOOKING_PARTY_GROUP();
            if (isNew)
            {
                if (await _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                    .AnyAsync(x =>
                    x.is_active == 1 &&
                    x.role_type == input.role_type && x.code == input.code))
                {
                    throw new AppException("Group code already exists.");
                }
                var entity = ObjectMapper.Map<EBOOKING_PARTY_GROUP>(input);
                entity.Id = 0;
                entity.pk = Guid.NewGuid().ToString();
                entity.Id = await _repositoryService.EbookingPartyGroupRepository.InsertAndGetIdAsync(entity);
                group = entity;
            }
            else
            {
                var entity = await _repositoryService.EbookingPartyGroupRepository.GetAll()
                    .FirstOrDefaultAsync(x => x.Id == input.Id && x.is_active == 1);
                if (entity == null)
                {
                    throw new AppException("Group not found or already exists.");
                }
                if (entity.code != input.code)
                {
                    if (await _repositoryService.EbookingPartyGroupRepository.GetAllReadonly()
                        .AnyAsync(x => x.is_active == 1 && x.role_type == input.role_type && x.code == input.code))
                    {
                        throw new AppException("Group code already exists.");
                    }
                }
                entity.code = input.code;
                entity.description = input.description;
                await _repositoryService.EbookingPartyGroupRepository.UpdateAsync(entity);
                group = entity;
            }
            await _repositoryService.EbookingPartyGroupOrgRepository.DeleteAsync(x => x.group_pk == group.pk);
            foreach (var gg in input.org_header_pks)
            {
                await _repositoryService.EbookingPartyGroupOrgRepository.InsertAsync(new EBOOKING_PARTY_GROUP_ORG
                {
                    Id = 0,
                    pk = Guid.NewGuid().ToString(),
                    group_pk = group.pk,
                    org_header_pk = gg,
                });
            }
            if (group.role_type == "AGENT")
            {
                _repositoryService.EbookingPartyGroupLinkRepository.Delete(a => a.agent_group_pk == group.pk);
                foreach (var ll in input.link_list)
                {
                    if (string.IsNullOrWhiteSpace(ll.consignee_group_pk)
                        && string.IsNullOrWhiteSpace(ll.shipper_group_pk))
                    {
                        continue;
                    }
                    await _repositoryService.EbookingPartyGroupLinkRepository.InsertAsync(new EBOOKING_PARTY_GROUP_LINK
                    {
                        Id = 0,
                        pk = Guid.NewGuid().ToString(),
                        agent_group_pk = group.pk,
                        consignee_group_pk = ll.consignee_group_pk,
                        shipper_group_pk = ll.shipper_group_pk
                    });
                }
            }
            else if (group.role_type == "CONSIGNEE")
            {
                _repositoryService.EbookingPartyGroupLinkRepository.Delete(a => a.consignee_group_pk == group.pk);
                foreach (var ll in input.link_list)
                {
                    if (string.IsNullOrWhiteSpace(ll.agent_group_pk)
                        && string.IsNullOrWhiteSpace(ll.shipper_group_pk))
                    {
                        continue;
                    }
                    await _repositoryService.EbookingPartyGroupLinkRepository.InsertAsync(new EBOOKING_PARTY_GROUP_LINK
                    {
                        Id = 0,
                        pk = Guid.NewGuid().ToString(),
                        agent_group_pk = ll.agent_group_pk,
                        consignee_group_pk = group.pk,
                        shipper_group_pk = ll.shipper_group_pk
                    });
                }
            }
            else if (group.role_type == "SHIPPER")
            {
                _repositoryService.EbookingPartyGroupLinkRepository.Delete(a => a.shipper_group_pk == group.pk);
                foreach (var ll in input.link_list)
                {
                    if (string.IsNullOrWhiteSpace(ll.agent_group_pk)
                        && string.IsNullOrWhiteSpace(ll.consignee_group_pk))
                    {
                        continue;
                    }
                    await _repositoryService.EbookingPartyGroupLinkRepository.InsertAsync(new EBOOKING_PARTY_GROUP_LINK
                    {
                        Id = 0,
                        pk = Guid.NewGuid().ToString(),
                        agent_group_pk = ll.agent_group_pk,
                        consignee_group_pk = ll.consignee_group_pk,
                        shipper_group_pk = group.pk,
                    });
                }
            }
            return ObjectMapper.Map<EbookingPartyGroupDtoOutput>(group);
        }
    }
}
