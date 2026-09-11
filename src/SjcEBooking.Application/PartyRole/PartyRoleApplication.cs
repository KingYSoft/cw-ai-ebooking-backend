using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Uow;
using Facade;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.Application.Common;
using SjcEBooking.Application.PartyRole.Dto;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace SjcEBooking.Application.PartyRole
{
    [AbpAuthorize(PermissionNameConsts.PERMISSION_SYSTEM_PARTY_ROLE)]
    public class PartyRoleApplication : SjcEBookingApplicationBase, IPartyRoleApplication
    {
        private readonly IRepositoryService _repositories;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private static readonly HashSet<string> FilterKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            "code", "description", "is_active",
        };

        public PartyRoleApplication(IRepositoryService repositories, IUnitOfWorkManager unitOfWorkManager)
        {
            _repositories = repositories;
            _unitOfWorkManager = unitOfWorkManager;
        }

        public async Task<PagedResultDto<PartyRoleQueryOutput>> QueryPage(PartyRoleQueryInput input)
        {
            input ??= new();
            var query = ApplyQuery(_repositories.EbookingPartyRoleRepository.GetAllReadonly(),
                _repositories.EbookingPartyRelationRepository.GetAllReadonly(), input);
            var total = await query.CountAsync();
            var descending = input.Sorting?.Contains("DESC", StringComparison.OrdinalIgnoreCase) == true;
            var sortKey = input.Sorting?.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.ToLowerInvariant();
            var ordered = sortKey switch
            {
                "code" => descending ? query.OrderByDescending(x => x.code) : query.OrderBy(x => x.code),
                "is_active" => descending ? query.OrderByDescending(x => x.is_active) : query.OrderBy(x => x.is_active),
                "relation_count" => descending ? query.OrderByDescending(x => x.relation_count) : query.OrderBy(x => x.relation_count),
                _ => descending ? query.OrderByDescending(x => x.id) : query.OrderBy(x => x.id),
            };
            var items = await ordered.ThenBy(x => x.id).Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();
            return new PagedResultDto<PartyRoleQueryOutput>(total, items);
        }

        public static IQueryable<PartyRoleQueryOutput> ApplyQuery(
            IQueryable<EBOOKING_PARTY_ROLE> roles, IQueryable<EBOOKING_PARTY_RELATION> relations, PartyRoleQueryInput input)
        {
            // description is ntext in the existing schema; convert before equality/filter operations.
            return roles.Select(role => new PartyRoleQueryOutput
            {
                id = role.Id,
                pk = role.pk,
                code = role.code,
                description = Convert.ToString(role.description),
                is_active = role.is_active,
                relation_count = relations.Count(relation => relation.role_relation_pk == role.pk),
            }).ApplyFilters(input?.filters, FilterKeys);
        }

        public async Task<PartyRoleDetailOutput> Detail(string pk)
        {
            pk = NormalizeInput(pk);
            if (pk == null)
                throw new AppException(L("RecordNotFound"));
            var role = await _repositories.EbookingPartyRoleRepository.GetAllReadonly().FirstOrDefaultAsync(x => x.pk == pk);
            if (role == null)
                throw new AppException(L("RecordNotFound"));
            return new PartyRoleDetailOutput
            {
                role_detail = new PartyRoleDto
                {
                    id = role.Id, pk = role.pk, code = role.code,
                    description = role.description, is_active = role.is_active,
                },
                relations = await QueryRelations(role.pk).ToListAsync(),
            };
        }

        private IQueryable<PartyRelationDto> QueryRelations(string pk)
        {
            var orgs = _repositories.OrgHeaderRepository.GetAllReadonly();
            return from relation in _repositories.EbookingPartyRelationRepository.GetAllReadonly()
                   where relation.role_relation_pk == pk
                   join agent in orgs on relation.agent_org_header_pk equals agent.pk into agents
                   from agent in agents.DefaultIfEmpty()
                   join consignee in orgs on relation.consignee_org_header_pk equals consignee.pk into consignees
                   from consignee in consignees.DefaultIfEmpty()
                   join shipper in orgs on relation.shipper_org_header_pk equals shipper.pk into shippers
                   from shipper in shippers.DefaultIfEmpty()
                   orderby relation.Id
                   select new PartyRelationDto
                   {
                       pk = relation.pk,
                       agent_org_header_pk = relation.agent_org_header_pk,
                       consignee_org_header_pk = relation.consignee_org_header_pk,
                       shipper_org_header_pk = relation.shipper_org_header_pk,
                       agent_org_code = agent == null ? null : agent.org_code,
                       agent_org_name = agent == null ? null : agent.org_full_name,
                       consignee_org_code = consignee == null ? null : consignee.org_code,
                       consignee_org_name = consignee == null ? null : consignee.org_full_name,
                       shipper_org_code = shipper == null ? null : shipper.org_code,
                       shipper_org_name = shipper == null ? null : shipper.org_full_name,
                   };
        }

        public async Task<PartyRoleSaveOutput> Save(PartyRoleSaveInput input)
        {
            var detail = input?.role_detail;
            var code = NormalizeInput(detail?.code);
            if (code == null || code.Length > 200)
                throw new AppException(L("PartyRole.InvalidCode"));
            if (detail.id < 0 || (detail.is_active != 0 && detail.is_active != 1))
                throw new AppException(L("PartyRole.InvalidRole"));
            var isNew = detail.id == 0;
            var rolePk = isNew ? Guid.NewGuid().ToString() : NormalizeInput(detail.pk);
            if (rolePk == null)
                throw new AppException(L("RecordNotFound"));

            using var uow = BeginTransaction();
            await _repositories.EbookingPartyRoleRepository.AcquireTransactionLockAsync(rolePk);
            var role = isNew ? new EBOOKING_PARTY_ROLE { pk = rolePk } :
                await _repositories.EbookingPartyRoleRepository.GetAll().FirstOrDefaultAsync(x => x.pk == rolePk && x.Id == detail.id);
            if (role == null)
                throw new AppException(L("RecordNotFound"));

            var existing = await _repositories.EbookingPartyRelationRepository.GetAll()
                .Where(x => x.role_relation_pk == role.pk).ToListAsync();
            await ValidateOrganizations(input);
            PartyRoleRelationChanges changes;
            try
            {
                changes = PartyRoleRelationChanges.Build(role.pk, existing, input);
            }
            catch (AppException exception)
            {
                throw new AppException(L(exception.Message));
            }

            role.code = code;
            role.description = detail.description;
            role.is_active = detail.is_active;
            if (isNew)
                await _repositories.EbookingPartyRoleRepository.InsertAsync(role);

            foreach (var deleted in changes.Deleted)
                await _repositories.EbookingPartyRelationRepository.DeleteAsync(deleted);
            foreach (var update in changes.Updated)
            {
                var tracked = existing.Single(x => x.pk == update.pk);
                tracked.agent_org_header_pk = update.agent_org_header_pk;
                tracked.consignee_org_header_pk = update.consignee_org_header_pk;
                tracked.shipper_org_header_pk = update.shipper_org_header_pk;
            }
            foreach (var added in changes.Added)
                await _repositories.EbookingPartyRelationRepository.InsertAsync(added);

            await uow.CompleteAsync();
            return new PartyRoleSaveOutput { id = role.Id, pk = role.pk };
        }

        public async Task Delete(PartyRoleDeleteInput input)
        {
            var pk = NormalizeInput(input?.pk);
            if (pk == null)
                throw new AppException(L("RecordNotFound"));
            using var uow = BeginTransaction();
            await _repositories.EbookingPartyRoleRepository.AcquireTransactionLockAsync(pk);
            var role = await _repositories.EbookingPartyRoleRepository.GetAll().FirstOrDefaultAsync(x => x.pk == pk);
            if (role == null)
                throw new AppException(L("RecordNotFound"));
            await _repositories.EbookingPartyRelationRepository.DeleteAsync(x => x.role_relation_pk == role.pk);
            await _repositories.EbookingPartyRoleRepository.DeleteAsync(role);
            await uow.CompleteAsync();
        }

        private IUnitOfWorkCompleteHandle BeginTransaction() => _unitOfWorkManager.Begin(new UnitOfWorkOptions
        {
            Scope = TransactionScopeOption.RequiresNew,
            IsTransactional = true,
            IsolationLevel = IsolationLevel.ReadCommitted,
        });

        private async Task ValidateOrganizations(PartyRoleSaveInput input)
        {
            var submitted = (input.added_relations ?? new()).Concat(input.updated_relations ?? new()).ToList();
            if (submitted.Any(x => x == null))
                throw new AppException(L("PartyRole.EmptyRelation"));
            var pks = submitted.SelectMany(x => new[]
            {
                NormalizeInput(x.agent_org_header_pk), NormalizeInput(x.consignee_org_header_pk), NormalizeInput(x.shipper_org_header_pk),
            }).Where(x => x != null).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var known = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            // Keep each SQL IN query below SQL Server's parameter limit for batch changes.
            foreach (var batch in pks.Chunk(1000))
            {
                var found = await _repositories.OrgHeaderRepository.GetAllReadonly()
                    .Where(x => batch.Contains(x.pk)).Select(x => x.pk).ToListAsync();
                foreach (var pk in found)
                    known[pk] = pk;
            }
            if (pks.Any(pk => !known.ContainsKey(pk)))
                throw new AppException(L("PartyRole.OrganizationNotFound"));
            foreach (var row in submitted)
            {
                row.agent_org_header_pk = Canonical(row.agent_org_header_pk);
                row.consignee_org_header_pk = Canonical(row.consignee_org_header_pk);
                row.shipper_org_header_pk = Canonical(row.shipper_org_header_pk);
            }
            string Canonical(string value) => NormalizeInput(value) is string pk ? known[pk] : null;
        }
    }
}
