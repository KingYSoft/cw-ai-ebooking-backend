using Facade;
using SjcEBooking.Application.PartyRole.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SjcEBooking.Application.PartyRole
{
    // Calculate and validate the final state before touching tracked entities.
    public class PartyRoleRelationChanges
    {
        public List<EBOOKING_PARTY_RELATION> Added { get; } = new();
        public List<EBOOKING_PARTY_RELATION> Updated { get; } = new();
        public List<EBOOKING_PARTY_RELATION> Deleted { get; } = new();

        public static PartyRoleRelationChanges Build(
            string rolePk, IReadOnlyCollection<EBOOKING_PARTY_RELATION> existing, PartyRoleSaveInput input)
        {
            var result = new PartyRoleRelationChanges();
            var current = existing.Where(x => Same(x.role_relation_pk, rolePk))
                .ToDictionary(x => x.pk, StringComparer.OrdinalIgnoreCase);
            var deletedPks = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var value in input.deleted_relation_pks ?? new())
            {
                var pk = Normalize(value);
                if (pk == null || !current.ContainsKey(pk))
                    throw new AppException("PartyRole.RelationNotOwned");
                if (!deletedPks.Add(pk))
                    throw new AppException("PartyRole.RepeatedChange");
                result.Deleted.Add(current[pk]);
            }

            var updates = new Dictionary<string, EBOOKING_PARTY_RELATION>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in input.updated_relations ?? new())
            {
                var pk = Normalize(row?.pk);
                if (pk == null || !current.ContainsKey(pk))
                    throw new AppException("PartyRole.RelationNotOwned");
                if (deletedPks.Contains(pk) || updates.ContainsKey(pk))
                    throw new AppException("PartyRole.RepeatedChange");
                var updated = ToEntity(row, rolePk, current[pk].pk);
                updates.Add(pk, updated);
            }

            foreach (var row in input.added_relations ?? new())
                result.Added.Add(ToEntity(row, rolePk, Guid.NewGuid().ToString()));

            var remaining = current.Values.Where(x => !deletedPks.Contains(x.pk))
                .Select(x => updates.TryGetValue(x.pk, out var update) ? update : x).ToList();

            // Reject exact duplicates even if an insertion would subsequently remove an ancestor.
            var tuples = new HashSet<(string, string, string)>();
            foreach (var row in remaining.Concat(result.Added))
            {
                if (!tuples.Add(Key(row)))
                    throw new AppException("PartyRole.DuplicateRelation");
            }

            // Only additions trigger cleanup. Updates and deletions never reconstruct ancestors.
            foreach (var row in remaining)
            {
                if (result.Added.Any(added => IsStrictPrefix(row, added)))
                {
                    result.Deleted.Add(current[row.pk]);
                    continue;
                }
                if (updates.TryGetValue(row.pk, out var update) &&
                    (current[row.pk].agent_org_header_pk != update.agent_org_header_pk ||
                     current[row.pk].consignee_org_header_pk != update.consignee_org_header_pk ||
                     current[row.pk].shipper_org_header_pk != update.shipper_org_header_pk))
                    result.Updated.Add(update);
            }
            return result;
        }

        public static string Normalize(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        public static bool IsStrictPrefix(EBOOKING_PARTY_RELATION candidate, EBOOKING_PARTY_RELATION added)
        {
            var prefix = Participants(candidate);
            var child = Participants(added);
            var last = Array.FindLastIndex(prefix, x => x != null);
            return last >= 0 && last < 2 &&
                Enumerable.Range(0, last + 1).All(i => Same(prefix[i], child[i])) &&
                child.Skip(last + 1).Any(x => x != null);
        }

        private static EBOOKING_PARTY_RELATION ToEntity(PartyRelationDto row, string rolePk, string pk)
        {
            if (row == null)
                throw new AppException("PartyRole.EmptyRelation");
            var entity = new EBOOKING_PARTY_RELATION
            {
                pk = pk,
                role_relation_pk = rolePk,
                agent_org_header_pk = Normalize(row.agent_org_header_pk),
                consignee_org_header_pk = Normalize(row.consignee_org_header_pk),
                shipper_org_header_pk = Normalize(row.shipper_org_header_pk),
            };
            if (Participants(entity).All(x => x == null))
                throw new AppException("PartyRole.EmptyRelation");
            return entity;
        }

        private static string[] Participants(EBOOKING_PARTY_RELATION row) => new[]
        {
            Normalize(row.agent_org_header_pk), Normalize(row.consignee_org_header_pk), Normalize(row.shipper_org_header_pk),
        };

        private static bool Same(string left, string right) =>
            string.Equals(Normalize(left), Normalize(right), StringComparison.OrdinalIgnoreCase);

        private static (string, string, string) Key(EBOOKING_PARTY_RELATION row) =>
            (Normalize(row.agent_org_header_pk)?.ToUpperInvariant(),
             Normalize(row.consignee_org_header_pk)?.ToUpperInvariant(),
             Normalize(row.shipper_org_header_pk)?.ToUpperInvariant());
    }
}
