using Abp;
using Abp.Authorization;
using Abp.Configuration.Startup;
using Abp.Modules;
using Abp.TestBase;
using Castle.MicroKernel.Registration;
using Moq;
using SjcEBooking.Application.PartyRole;
using SjcEBooking.Application.PartyRole.Dto;
using SjcEBooking.DomainService.Authorization;
using SjcEBooking.DomainService.Localization;
using SjcEBooking.DomainService.Repositories;
using Shouldly;
using System.Globalization;
using System.Threading.Tasks;
using Xunit;

namespace SjcEBooking.Tests.PartyRole
{
    public class PartyRoleAuthorization_Tests : AbpIntegratedTestBase<PartyRoleAuthorizationTestModule>
    {
        [Theory]
        [InlineData("query", false)]
        [InlineData("detail", false)]
        [InlineData("save", false)]
        [InlineData("delete", false)]
        [InlineData("query", true)]
        [InlineData("detail", true)]
        [InlineData("save", true)]
        [InlineData("delete", true)]
        public async Task Real_Abp_Service_Proxy_Rejects_Anonymous_And_Unauthorized_Callers(string action, bool loggedIn)
        {
            AbpSession.UserId = loggedIn ? 123 : null;
            var service = Resolve<IPartyRoleApplication>();
            // The strict repository mock would fail if authorization let execution reach a repository.
            await Should.ThrowAsync<AbpAuthorizationException>(() => action switch
            {
                "query" => service.QueryPage(new()),
                "detail" => service.Detail("ROLE"),
                "save" => service.Save(new PartyRoleSaveInput { role_detail = new() { code = "CODE" } }),
                _ => service.Delete(new() { pk = "ROLE" }),
            });
            if (loggedIn)
                Resolve<PartyRoleDenyPermissionChecker>().LastPermission.ShouldBe(PermissionNameConsts.PERMISSION_SYSTEM_PARTY_ROLE);
        }

        [Fact]
        public void Permission_Is_Registered_Under_System_With_English_And_Chinese_Resources()
        {
            var permission = Resolve<IPermissionManager>().GetPermission(PermissionNameConsts.PERMISSION_SYSTEM_PARTY_ROLE);
            permission.Parent.Name.ShouldBe(PermissionNameConsts.PERMISSION_SYSTEM);
            var source = Resolve<Abp.Localization.ILocalizationManager>().GetSource("SjcEBooking");
            source.GetString("Permission.System.PartyRole", CultureInfo.GetCultureInfo("en")).ShouldBe("Party Role");
            source.GetString("Permission.System.PartyRole", CultureInfo.GetCultureInfo("zh-Hans")).ShouldBe("参与方角色");
        }
    }

    [DependsOn(typeof(AbpTestBaseModule))]
    public class PartyRoleAuthorizationTestModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Authorization.Providers.Add<MyAuthorizationProvider>();
            SjcEBookingLocalizationConfigurer.Configure(Configuration.Localization);
            Configuration.ReplaceService<IPermissionChecker, PartyRoleDenyPermissionChecker>(Abp.Dependency.DependencyLifeStyle.Singleton);
        }

        public override void Initialize()
        {
            IocManager.IocContainer.Register(Component.For<IRepositoryService>().Instance(new Mock<IRepositoryService>(MockBehavior.Strict).Object));
            IocManager.Register<IPartyRoleApplication, PartyRoleApplication>();
        }
    }

    public class PartyRoleDenyPermissionChecker : IPermissionChecker
    {
        public string LastPermission { get; private set; }
        public bool IsGranted(string permissionName) { LastPermission = permissionName; return false; }
        public Task<bool> IsGrantedAsync(string permissionName) => Task.FromResult(IsGranted(permissionName));
        public bool IsGranted(UserIdentifier user, string permissionName) => IsGranted(permissionName);
        public Task<bool> IsGrantedAsync(UserIdentifier user, string permissionName) => IsGrantedAsync(permissionName);
    }
}
