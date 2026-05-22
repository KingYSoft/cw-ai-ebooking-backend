using Abp;
using Abp.Authorization;
using SjcEBooking.DomainService.Authorization.User;
using System.Threading.Tasks;

namespace SjcEBooking.DomainService.Authorization
{
    public class MyPermissionChecker : SjcEBookingDomainServiceBase, IPermissionChecker, ISjcEBookingDomainServiceBase
    {
        private readonly IUserManager _userManager;
        public MyPermissionChecker(IUserManager userManager)
        {
            _userManager = userManager;
        }
        public bool IsGranted(string permissionName)
        {
            return IsGrantedAsync(permissionName).GetAwaiter().GetResult();
        }

        public bool IsGranted(UserIdentifier user, string permissionName)
        {
            return IsGrantedAsync(user, permissionName).GetAwaiter().GetResult();
        }

        public async Task<bool> IsGrantedAsync(string permissionName)
        {
            return AbpSession.UserId.HasValue && await IsGrantedAsync(AbpSession.UserId.Value, permissionName);
        }

        public async Task<bool> IsGrantedAsync(UserIdentifier user, string permissionName)
        {
            return await IsGrantedAsync(user.UserId, permissionName);
        }

        public virtual async Task<bool> IsGrantedAsync(long userId, string permissionName)
        {
            return await _userManager.IsGrantedAsync(userId, permissionName);
        }
    }
}