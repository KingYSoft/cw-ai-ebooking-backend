using Facade;
using SjcEBooking.Application.PartyRole;
using SjcEBooking.Application.PartyRole.Dto;
using SjcEBooking.DomainService.Share.Po;
using Shouldly;
using System;
using System.Linq;
using Xunit;

namespace SjcEBooking.Tests.PartyRole
{
    public class PartyRoleRelationChanges_Tests
    {
        [Theory]
        [InlineData("A", null, null)]
        [InlineData(null, "C", null)]
        [InlineData(null, null, "S")]
        [InlineData("A", "C", null)]
        [InlineData("A", null, "S")]
        [InlineData(null, "C", "S")]
        [InlineData("A", "C", "S")]
        public void Accepts_All_Seven_Nonempty_Combinations(string agent, string consignee, string shipper)
        {
            var changes = Build(new PartyRoleSaveInput { added_relations = { Row(agent, consignee, shipper) } });
            changes.Added.Count.ShouldBe(1);
            changes.Added.Single().role_relation_pk.ShouldBe("ROLE");
            Guid.TryParse(changes.Added.Single().pk, out _).ShouldBeTrue();
        }

        [Fact]
        public void Empty_Role_Is_Allowed_But_Empty_Relation_Is_Rejected()
        {
            Build(new()).Added.ShouldBeEmpty();
            Should.Throw<AppException>(() => Build(new() { added_relations = { Row(" ", "", null) } }))
                .Message.ShouldBe("PartyRole.EmptyRelation");
        }

        [Fact]
        public void Normalizes_Blanks_And_Generates_Server_Pk()
        {
            var row = Row("  A  ", "  ", "");
            row.pk = "CLIENT-PK";
            var added = Build(new() { added_relations = { row } }).Added.Single();
            added.agent_org_header_pk.ShouldBe("A");
            added.consignee_org_header_pk.ShouldBeNull();
            added.shipper_org_header_pk.ShouldBeNull();
            added.pk.ShouldNotBe(row.pk);
        }

        [Fact]
        public void Duplicate_Additions_Are_Rejected_After_Normalization()
        {
            Should.Throw<AppException>(() => Build(new()
            {
                added_relations = { Row("A", null, "S"), Row(" A ", "", "S") },
            })).Message.ShouldBe("PartyRole.DuplicateRelation");
        }

        [Fact]
        public void Duplicate_Of_Unchanged_Relation_Is_Rejected_But_Another_Role_Does_Not_Conflict()
        {
            var current = Entity("A", null, "S");
            var input = new PartyRoleSaveInput { added_relations = { Row("A", null, "S") } };
            Should.Throw<AppException>(() => Build(input, current)).Message.ShouldBe("PartyRole.DuplicateRelation");
            current.role_relation_pk = "FOREIGN";
            Build(input, current).Added.Count.ShouldBe(1);
        }

        [Fact]
        public void Updates_Are_Checked_Against_Unchanged_And_Other_Updated_Rows()
        {
            var first = Entity("A", null, null, "1");
            var second = Entity(null, "C", null, "2");
            Should.Throw<AppException>(() => Build(new()
            {
                updated_relations = { Row(null, "C", null, "1") },
            }, first, second)).Message.ShouldBe("PartyRole.DuplicateRelation");
            Should.Throw<AppException>(() => Build(new()
            {
                updated_relations = { Row("A", "C", "S", "1"), Row("A", "C", "S", "2") },
            }, first, second)).Message.ShouldBe("PartyRole.DuplicateRelation");
        }

        [Theory]
        [InlineData("A", "C", null, "A", "C", "S", true)]
        [InlineData("A", null, null, "A", "C", "S", true)]
        [InlineData("A", null, null, "A", null, "S", true)]
        [InlineData(null, "C", null, "A", "C", "S", false)]
        [InlineData(null, "C", null, null, "C", "S", true)]
        [InlineData("A", "C", null, "A", "D", "S", false)]
        [InlineData("A", "C", null, "B", "C", "S", false)]
        [InlineData("A", "C", null, "A", null, "S", false)]
        [InlineData("A", null, "S", "A", "C", "S", false)]
        [InlineData(null, null, "S", "A", "C", "S", false)]
        [InlineData("A", "C", "S", "A", "C", "T", false)]
        [InlineData(null, null, null, "A", "C", "S", false)]
        public void Insertion_Cleanup_Obeys_Strict_Prefix_And_Null_Boundaries(
            string a, string c, string s, string childA, string childC, string childS, bool removes)
        {
            var current = Entity(a, c, s);
            var changes = Build(new() { added_relations = { Row(childA, childC, childS) } }, current);
            changes.Deleted.Contains(current).ShouldBe(removes);
        }

        [Fact]
        public void One_Addition_Removes_All_Persisted_Ancestors_And_Keeps_Sibling()
        {
            var first = Entity("A", null, null, "1");
            var second = Entity("A", "C", null, "2");
            var sibling = Entity("A", "D", null, "3");
            var changes = Build(new() { added_relations = { Row("A", "C", "S") } }, first, second, sibling);
            changes.Deleted.Select(x => x.pk).ShouldBe(new[] { "1", "2" });
            changes.Updated.ShouldBeEmpty();
        }

        [Fact]
        public void Updating_A_Child_Does_Not_Remove_Ancestor_And_Deleting_Last_Child_Does_Not_Rebuild_It()
        {
            var ancestor = Entity("A", null, null, "1");
            var child = Entity("B", "C", "S", "2");
            var changes = Build(new() { updated_relations = { Row("A", "C", "S", "2") } }, ancestor, child);
            changes.Deleted.ShouldBeEmpty();
            changes.Updated.Count.ShouldBe(1);
            var deletion = Build(new() { deleted_relation_pks = { "2" } }, child);
            deletion.Added.ShouldBeEmpty();
            deletion.Deleted.Single().ShouldBeSameAs(child);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Foreign_Role_Changes_Are_Rejected(bool update)
        {
            var foreign = Entity("A", "C", "S", "FOREIGN-RELATION");
            foreign.role_relation_pk = "FOREIGN";
            var input = new PartyRoleSaveInput();
            if (update) input.updated_relations.Add(Row("A", null, null, foreign.pk));
            else input.deleted_relation_pks.Add(foreign.pk);
            Should.Throw<AppException>(() => Build(input, foreign)).Message.ShouldBe("PartyRole.RelationNotOwned");
        }

        [Fact]
        public void Rejects_Conflicting_Update_Delete_And_Missing_Pk()
        {
            var existing = Entity("A", null, null);
            Should.Throw<AppException>(() => Build(new()
            {
                updated_relations = { Row("A", "C", null, existing.pk) },
                deleted_relation_pks = { existing.pk },
            }, existing)).Message.ShouldBe("PartyRole.RepeatedChange");
            Should.Throw<AppException>(() => Build(new()
            {
                updated_relations = { Row("A", "C", null) },
            }, existing)).Message.ShouldBe("PartyRole.RelationNotOwned");
        }

        [Fact]
        public void Unchanged_Rows_Are_Not_Rewritten_And_Validation_Does_Not_Mutate_Current_Rows()
        {
            var creation = new DateTime(2020, 1, 1);
            var existing = Entity("A", "C", null);
            existing.Id = 123;
            existing.CreationTime = creation;
            existing.CreatorUserId = 42;
            var changes = Build(new() { updated_relations = { Row("A", "C", "", existing.pk) } }, existing);
            changes.Updated.ShouldBeEmpty();
            changes = Build(new() { updated_relations = { Row("A", "C", "S", existing.pk) } }, existing);
            changes.Updated.Single().pk.ShouldBe(existing.pk);
            existing.Id.ShouldBe(123);
            existing.CreationTime.ShouldBe(creation);
            existing.CreatorUserId.ShouldBe(42);
            existing.shipper_org_header_pk.ShouldBeNull();
        }

        [Fact]
        public void Explicit_Update_Normalizes_Legacy_Blanks_To_Null()
        {
            var existing = Entity("A", " ", "");
            var changes = Build(new() { updated_relations = { Row("A", "", null, existing.pk) } }, existing);
            changes.Updated.Single().consignee_org_header_pk.ShouldBeNull();
            changes.Updated.Single().shipper_org_header_pk.ShouldBeNull();
        }

        [Fact]
        public void Delete_And_Add_Same_Tuple_Is_Allowed_With_New_Server_Identity()
        {
            var existing = Entity("A", "C", "S");
            var changes = Build(new()
            {
                deleted_relation_pks = { existing.pk }, added_relations = { Row("A", "C", "S") },
            }, existing);
            changes.Added.Single().pk.ShouldNotBe(existing.pk);
            changes.Deleted.Single().ShouldBeSameAs(existing);
        }

        private static PartyRoleRelationChanges Build(PartyRoleSaveInput input, params EBOOKING_PARTY_RELATION[] existing) =>
            PartyRoleRelationChanges.Build("ROLE", existing, input);

        private static PartyRelationDto Row(string a, string c, string s, string pk = null) => new()
        {
            pk = pk, agent_org_header_pk = a, consignee_org_header_pk = c, shipper_org_header_pk = s,
        };

        private static EBOOKING_PARTY_RELATION Entity(string a, string c, string s, string pk = "RELATION") => new()
        {
            pk = pk, role_relation_pk = "ROLE", agent_org_header_pk = a, consignee_org_header_pk = c, shipper_org_header_pk = s,
        };
    }
}
