using Abp.Dependency;
using Abp.TestBase;
using Castle.Core.Logging;

namespace SjcEBooking.Tests
{
    public abstract class SjcEBookingTestBase : AbpIntegratedTestBase<SjcEBookingTestModule>
    {
        public ILogger Logger { get; set; }
        protected SjcEBookingTestBase()
            : base(true, IocManager.Instance)
        {
            AbpSession.TenantId = 1;
            AbpSession.UserId = 10000;
            Logger = Resolve<ILogger>();
        }
    }
}
