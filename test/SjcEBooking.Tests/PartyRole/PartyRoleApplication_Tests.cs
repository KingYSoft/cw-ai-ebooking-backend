using Abp.Authorization;
using Abp.Domain.Uow;
using Abp.Localization;
using Facade;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;
using SjcEBooking.Application.Common.Dto;
using SjcEBooking.Application.PartyRole;
using SjcEBooking.Application.PartyRole.Dto;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;
using SjcEBooking.DomainService.Share.Repositories;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using System.Transactions;
using Xunit;

namespace SjcEBooking.Tests.PartyRole
{
    public class PartyRoleApplication_Tests
    {
        [Fact]
        public async Task Save_New_Empty_Role_Generates_Identity_And_Trims_Code()
        {
            using var fixture = new Fixture();
            var input = new PartyRoleSaveInput { role_detail = new() { pk = "CLIENT", code = "  Test  " } };
            var saved = await fixture.Service.Save(input);
            saved.id.ShouldBeGreaterThan(0);
            Guid.TryParse(saved.pk, out _).ShouldBeTrue();
            saved.pk.ShouldNotBe("CLIENT");
            fixture.Db.Set<EBOOKING_PARTY_ROLE>().Single(x => x.pk == saved.pk).code.ShouldBe("Test");
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().ShouldBeEmpty();
            fixture.LockedPks.ShouldBe(new[] { saved.pk });
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("TOO-LONG")]
        public async Task Save_Rejects_Invalid_Code(string code)
        {
            using var fixture = new Fixture();
            if (code == "TOO-LONG") code = new string('x', 201);
            await Should.ThrowAsync<AppException>(() => fixture.Service.Save(new()
            {
                role_detail = new() { code = code },
            }));
            fixture.Db.Set<EBOOKING_PARTY_ROLE>().Single().code.ShouldBe("Original");
        }

        [Fact]
        public async Task Save_Accepts_Code_With_200_Characters_And_Inactive_Status()
        {
            using var fixture = new Fixture();
            var saved = await fixture.Service.Save(new()
            {
                role_detail = new() { code = new string('x', 200), is_active = 0 },
            });
            (await fixture.Service.Detail(saved.pk)).role_detail.is_active.ShouldBe(0);
        }

        [Fact]
        public async Task Save_Preserves_Existing_Ids_Pks_And_Creation_Info_While_Applying_Delta()
        {
            using var fixture = new Fixture();
            var role = fixture.Role;
            var untouched = fixture.AddRelation("A", "C", "S");
            var updated = fixture.AddRelation(null, "C", null);
            var roleCreation = role.CreationTime;
            var relationCreation = updated.CreationTime;
            var updatedId = updated.Id;
            var input = fixture.Input();
            input.role_detail.code = "Changed";
            input.role_detail.is_active = 0;
            input.updated_relations.Add(new() { pk = updated.pk, consignee_org_header_pk = " C ", shipper_org_header_pk = "S" });
            input.added_relations.Add(new() { pk = "CLIENT", agent_org_header_pk = "A", shipper_org_header_pk = "S" });
            var saved = await fixture.Service.Save(input);
            saved.id.ShouldBe(role.Id);
            saved.pk.ShouldBe(role.pk);
            fixture.Db.ChangeTracker.Clear();
            var persistedRole = fixture.Db.Set<EBOOKING_PARTY_ROLE>().Single();
            persistedRole.CreationTime.ShouldBe(roleCreation);
            persistedRole.CreatorUserId.ShouldBe(10);
            persistedRole.create_user.ShouldBe("Original creator");
            persistedRole.is_active.ShouldBe(0);
            var persisted = fixture.Db.Set<EBOOKING_PARTY_RELATION>().Single(x => x.pk == updated.pk);
            persisted.Id.ShouldBe(updatedId);
            persisted.CreationTime.ShouldBe(relationCreation);
            persisted.CreatorUserId.ShouldBe(11);
            persisted.shipper_org_header_pk.ShouldBe("S");
            var unchanged = fixture.Db.Set<EBOOKING_PARTY_RELATION>().Single(x => x.pk == untouched.pk);
            unchanged.Id.ShouldBe(untouched.Id);
            unchanged.CreationTime.ShouldBe(untouched.CreationTime);
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().Count().ShouldBe(3);
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().Any(x => x.pk == "CLIENT").ShouldBeFalse();
        }

        [Fact]
        public async Task Added_Relation_Removes_Ancestors_Only_From_This_Role()
        {
            using var fixture = new Fixture();
            fixture.AddRelation("A", null, null);
            fixture.AddRelation("A", "C", null);
            var boundary = fixture.AddRelation(null, "C", null);
            var foreign = fixture.AddRelation("A", "C", null, "FOREIGN");
            var input = fixture.Input();
            input.added_relations.Add(new() { agent_org_header_pk = "A", consignee_org_header_pk = "C", shipper_org_header_pk = "S" });
            await fixture.Service.Save(input);
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().Count().ShouldBe(3);
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().Any(x => x.pk == boundary.pk).ShouldBeTrue();
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().Any(x => x.pk == foreign.pk).ShouldBeTrue();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Foreign_Role_Update_Or_Delete_Fails_Without_Changing_Role(bool update)
        {
            using var fixture = new Fixture();
            var foreign = fixture.AddRelation("A", null, null, "FOREIGN");
            var input = fixture.Input();
            input.role_detail.code = "Must not persist";
            if (update) input.updated_relations.Add(new() { pk = foreign.pk, agent_org_header_pk = "A", consignee_org_header_pk = "C" });
            else input.deleted_relation_pks.Add(foreign.pk);
            await Should.ThrowAsync<AppException>(() => fixture.Service.Save(input));
            fixture.Db.ChangeTracker.Clear();
            fixture.Db.Set<EBOOKING_PARTY_ROLE>().Single().code.ShouldBe("Original");
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().Single().consignee_org_header_pk.ShouldBeNull();
        }

        [Fact]
        public async Task Nonexistent_Organization_Is_Rejected_Before_Mutations()
        {
            using var fixture = new Fixture();
            var input = fixture.Input();
            input.role_detail.code = "Must not persist";
            input.added_relations.Add(new() { agent_org_header_pk = "MISSING" });
            await Should.ThrowAsync<AppException>(() => fixture.Service.Save(input));
            fixture.Db.ChangeTracker.Clear();
            fixture.Db.Set<EBOOKING_PARTY_ROLE>().Single().code.ShouldBe("Original");
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().ShouldBeEmpty();
        }

        [Fact]
        public async Task Mismatched_Role_Id_And_Pk_Is_Rejected()
        {
            using var fixture = new Fixture();
            var input = fixture.Input();
            input.role_detail.id++;
            await Should.ThrowAsync<AppException>(() => fixture.Service.Save(input));
            fixture.Db.Set<EBOOKING_PARTY_ROLE>().Single().code.ShouldBe("Original");
        }

        [Fact]
        public async Task Detail_Displays_Inactive_And_Unflagged_Organizations_With_Null_Participants()
        {
            using var fixture = new Fixture();
            fixture.AddRelation("A", null, "S");
            var detail = await fixture.Service.Detail(fixture.Role.pk);
            var row = detail.relations.Single();
            row.agent_org_header_pk.ShouldBe("A");
            row.agent_org_code.ShouldBe("Agent code");
            row.agent_org_name.ShouldBe("Agent name");
            row.shipper_org_name.ShouldBe("Shipper name");
            row.consignee_org_code.ShouldBeNull();
            row.consignee_org_name.ShouldBeNull();
        }

        [Fact]
        public async Task Save_Failure_After_Flush_Rolls_Back_Role_And_Ancestor_Deletion()
        {
            using var fixture = new Fixture();
            var ancestor = fixture.AddRelation("A", null, null);
            fixture.FailAfterFlush = true;
            var input = fixture.Input();
            input.role_detail.code = "Must roll back";
            input.added_relations.Add(new() { agent_org_header_pk = "A", consignee_org_header_pk = "C", shipper_org_header_pk = "S" });
            await Should.ThrowAsync<InvalidOperationException>(() => fixture.Service.Save(input));
            fixture.Db.ChangeTracker.Clear();
            fixture.Db.Set<EBOOKING_PARTY_ROLE>().Single().code.ShouldBe("Original");
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().Single().pk.ShouldBe(ancestor.pk);
        }

        [Fact]
        public async Task Delete_Is_Atomic_And_Uses_The_Same_Role_Lock_As_Save()
        {
            using var fixture = new Fixture();
            var own = fixture.AddRelation("A", null, null);
            var foreign = fixture.AddRelation(null, "C", null, "FOREIGN");
            await fixture.Service.Save(fixture.Input());
            fixture.FailAfterFlush = true;
            await Should.ThrowAsync<InvalidOperationException>(() => fixture.Service.Delete(new() { pk = fixture.Role.pk }));
            fixture.Db.ChangeTracker.Clear();
            fixture.Db.Set<EBOOKING_PARTY_ROLE>().Count().ShouldBe(1);
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().Count().ShouldBe(2);
            fixture.FailAfterFlush = false;
            await fixture.Service.Delete(new() { pk = fixture.Role.pk });
            fixture.Db.Set<EBOOKING_PARTY_ROLE>().ShouldBeEmpty();
            fixture.Db.Set<EBOOKING_PARTY_RELATION>().Single().pk.ShouldBe(foreign.pk);
            fixture.LockedPks.ShouldBe(new[] { fixture.Role.pk, fixture.Role.pk, fixture.Role.pk });
        }

        [Fact]
        public void Query_Filters_Include_Both_Statuses_And_Count_Relations_Per_Role()
        {
            var roles = new[]
            {
                new EBOOKING_PARTY_ROLE { Id = 1, pk = "1", code = "ABC", description = "Matching description", is_active = 1 },
                new EBOOKING_PARTY_ROLE { Id = 2, pk = "2", code = "ABD", description = "Inactive", is_active = 0 },
            }.AsQueryable();
            var relations = new[] { new EBOOKING_PARTY_RELATION { role_relation_pk = "1" } }.AsQueryable();
            var all = PartyRoleApplication.ApplyQuery(roles, relations, new()).ToList();
            all.Count.ShouldBe(2);
            all[0].relation_count.ShouldBe(1);
            all[1].relation_count.ShouldBe(0);
            PartyRoleApplication.ApplyQuery(roles, relations, new()
            {
                filters = { new() { key = "is_active", op = "Equal", val = "0" } },
            }).Single().pk.ShouldBe("2");
            PartyRoleApplication.ApplyQuery(roles, relations, new()
            {
                filters = { new() { key = "code", op = "Contain", val = "AB" }, new() { key = "description", op = "Contain", val = "Matching" } },
            }).Single().pk.ShouldBe("1");
        }

        [Fact]
        public void Query_Translates_Ntext_Description_Filter_To_SqlServer_Conversion()
        {
            using var db = new PartyRoleTestDbContext(new DbContextOptionsBuilder<PartyRoleTestDbContext>()
                .UseSqlServer("Server=localhost;Database=unused;Integrated Security=true;TrustServerCertificate=true").Options);
            var sql = PartyRoleApplication.ApplyQuery(db.Set<EBOOKING_PARTY_ROLE>(), db.Set<EBOOKING_PARTY_RELATION>(), new()
            {
                filters = { new() { key = "description", op = "Equal", val = "description" } },
            }).ToQueryString();
            sql.ShouldContain("CONVERT(nvarchar(max)");
            sql.ShouldContain("COUNT(*)");
        }

        [Fact]
        public void Service_Requires_Party_Role_Permission()
        {
            typeof(PartyRoleApplication).GetCustomAttribute<AbpAuthorizeAttribute>().Permissions
                .ShouldContain(PermissionNameConsts.PERMISSION_SYSTEM_PARTY_ROLE);
        }

        private sealed class Fixture : IDisposable
        {
            private readonly SqliteConnection _connection;
            public PartyRoleTestDbContext Db { get; }
            public PartyRoleApplication Service { get; }
            public EBOOKING_PARTY_ROLE Role { get; }
            public bool FailAfterFlush { get; set; }
            public List<string> LockedPks { get; } = new();
            private bool _locked;

            public Fixture()
            {
                _connection = new SqliteConnection("Data Source=:memory:");
                _connection.Open();
                Db = new PartyRoleTestDbContext(new DbContextOptionsBuilder<PartyRoleTestDbContext>().UseSqlite(_connection).Options);
                Db.Database.EnsureCreated();
                Role = new EBOOKING_PARTY_ROLE
                {
                    pk = Guid.NewGuid().ToString(), code = "Original", is_active = 1,
                    CreationTime = new DateTime(2020, 1, 1), CreatorUserId = 10, create_user = "Original creator",
                };
                Db.Add(Role);
                Db.AddRange(new[]
                {
                    new ORG_HEADER { pk = "A", org_code = "Agent code", org_full_name = "Agent name", org_is_active = 0 },
                    new ORG_HEADER { pk = "C", org_code = "Consignee code", org_full_name = "Consignee name" },
                    new ORG_HEADER { pk = "S", org_code = "Shipper code", org_full_name = "Shipper name" },
                });
                Db.SaveChanges();

                var roles = new Mock<IEbookingPartyRoleRepository>();
                roles.Setup(x => x.AcquireTransactionLockAsync(It.IsAny<string>())).Returns<string>(pk =>
                {
                    Db.Database.CurrentTransaction.ShouldNotBeNull();
                    _locked = true;
                    LockedPks.Add(pk);
                    return Task.CompletedTask;
                });
                roles.Setup(x => x.GetAll()).Returns(() => { _locked.ShouldBeTrue(); return Db.Set<EBOOKING_PARTY_ROLE>(); });
                roles.Setup(x => x.GetAllReadonly()).Returns(() => Db.Set<EBOOKING_PARTY_ROLE>().AsNoTracking());
                roles.Setup(x => x.InsertAsync(It.IsAny<EBOOKING_PARTY_ROLE>())).Returns<EBOOKING_PARTY_ROLE>(x =>
                {
                    Db.Add(x); return Task.FromResult(x);
                });
                roles.Setup(x => x.DeleteAsync(It.IsAny<EBOOKING_PARTY_ROLE>())).Returns<EBOOKING_PARTY_ROLE>(x =>
                {
                    Db.Remove(x); return Task.CompletedTask;
                });
                var relations = new Mock<IEbookingPartyRelationRepository>();
                relations.Setup(x => x.GetAll()).Returns(() => { _locked.ShouldBeTrue(); return Db.Set<EBOOKING_PARTY_RELATION>(); });
                relations.Setup(x => x.GetAllReadonly()).Returns(() => Db.Set<EBOOKING_PARTY_RELATION>().AsNoTracking());
                relations.Setup(x => x.InsertAsync(It.IsAny<EBOOKING_PARTY_RELATION>())).Returns<EBOOKING_PARTY_RELATION>(x =>
                {
                    Db.Add(x); return Task.FromResult(x);
                });
                relations.Setup(x => x.DeleteAsync(It.IsAny<EBOOKING_PARTY_RELATION>())).Returns<EBOOKING_PARTY_RELATION>(x =>
                {
                    Db.Remove(x); return Task.CompletedTask;
                });
                relations.Setup(x => x.DeleteAsync(It.IsAny<Expression<Func<EBOOKING_PARTY_RELATION, bool>>>()))
                    .Returns<Expression<Func<EBOOKING_PARTY_RELATION, bool>>>(predicate =>
                    {
                        Db.RemoveRange(Db.Set<EBOOKING_PARTY_RELATION>().Where(predicate)); return Task.CompletedTask;
                    });
                var orgs = new Mock<IOrgHeaderRepository>();
                orgs.Setup(x => x.GetAllReadonly()).Returns(() => Db.Set<ORG_HEADER>().AsNoTracking());
                var repositories = new Mock<IRepositoryService>();
                repositories.SetupGet(x => x.EbookingPartyRoleRepository).Returns(roles.Object);
                repositories.SetupGet(x => x.EbookingPartyRelationRepository).Returns(relations.Object);
                repositories.SetupGet(x => x.OrgHeaderRepository).Returns(orgs.Object);
                var manager = new Mock<IUnitOfWorkManager>();
                manager.Setup(x => x.Begin(It.IsAny<UnitOfWorkOptions>())).Returns<UnitOfWorkOptions>(options =>
                {
                    options.IsTransactional.ShouldBe(true);
                    options.Scope.ShouldBe(TransactionScopeOption.RequiresNew);
                    options.IsolationLevel.ShouldBe(IsolationLevel.ReadCommitted);
                    _locked = false;
                    return new TransactionHandle(this);
                });
                Service = new PartyRoleApplication(repositories.Object, manager.Object)
                {
                    LocalizationManager = NullLocalizationManager.Instance,
                };
            }

            public PartyRoleSaveInput Input() => new()
            {
                role_detail = new() { id = Role.Id, pk = Role.pk, code = Role.code, description = Role.description, is_active = Role.is_active },
            };

            public EBOOKING_PARTY_RELATION AddRelation(string a, string c, string s, string rolePk = null)
            {
                var row = new EBOOKING_PARTY_RELATION
                {
                    pk = Guid.NewGuid().ToString(), role_relation_pk = rolePk ?? Role.pk,
                    agent_org_header_pk = a, consignee_org_header_pk = c, shipper_org_header_pk = s,
                    CreationTime = new DateTime(2021, 1, 1), CreatorUserId = 11,
                };
                Db.Add(row);
                Db.SaveChanges();
                return row;
            }

            public void Dispose() { Db.Dispose(); _connection.Dispose(); }

            private sealed class TransactionHandle : IUnitOfWorkCompleteHandle
            {
                private readonly Fixture _fixture;
                private readonly IDbContextTransaction _transaction;
                public TransactionHandle(Fixture fixture)
                {
                    _fixture = fixture;
                    _transaction = fixture.Db.Database.BeginTransaction();
                }
                public void Complete() => CompleteAsync().GetAwaiter().GetResult();
                public async Task CompleteAsync()
                {
                    await _fixture.Db.SaveChangesAsync();
                    if (_fixture.FailAfterFlush) throw new InvalidOperationException("Injected failure after flush");
                    await _transaction.CommitAsync();
                }
                public void Dispose() => _transaction.Dispose();
            }
        }

        private sealed class PartyRoleTestDbContext : DbContext
        {
            public PartyRoleTestDbContext(DbContextOptions<PartyRoleTestDbContext> options) : base(options) { }
            protected override void OnModelCreating(ModelBuilder builder)
            {
                builder.Entity<EBOOKING_PARTY_ROLE>();
                builder.Entity<EBOOKING_PARTY_RELATION>();
                builder.Entity<ORG_HEADER>();
            }
        }
    }
}
