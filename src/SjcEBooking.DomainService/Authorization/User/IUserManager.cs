

using Abp.Authorization;
using SjcEBooking.DomainService.Authorization.User.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Authorization.User
{
    public interface IUserManager : ISjcEBookingDomainServiceBase
    {

        Task<bool> IsGrantedAsync(long userId, string permissionName);
        /// <summary>
        /// 检查用户的权限
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        Task<bool> IsGrantedAsync(long userId, Permission permission);


        Task<UserInformationDto> UserInformation(long userId);

    }
}