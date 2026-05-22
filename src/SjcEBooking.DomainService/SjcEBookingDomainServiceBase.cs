using Abp.Runtime.Session;
using SjcEBooking.DomainService.Share;

namespace SjcEBooking.DomainService
{
    public abstract class SjcEBookingDomainServiceBase : Abp.Domain.Services.DomainService,
        ISjcEBookingDomainServiceBase
    {
        public IAbpSession AbpSession { get; set; }
        protected SjcEBookingDomainServiceBase()
            : base()
        {
            LocalizationSourceName = SjcEBookingConsts.LocalizationSourceName;
            AbpSession = NullAbpSession.Instance;
        }
    }
}
