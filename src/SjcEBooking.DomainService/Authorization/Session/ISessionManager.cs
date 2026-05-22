
using Abp.Authorization;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Authorization.Session
{
    public interface ISessionManager : ISjcEBookingDomainServiceBase
    {
        Task<UserSessionInfoDto> UserSession();
    }
}