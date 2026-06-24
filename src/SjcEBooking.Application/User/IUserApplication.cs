using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Application.User.Dto;
using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Authorization.User.Dto;

namespace SjcEBooking.Application.User
{
    public interface IUserApplication : ISjcEBookingApplicationBase
    {
        Task<UserLoginDtoOutput> Login(UserLoginInput input);
        // Task<UserLoginDtoOutput> SwitchBranch(UserSwitchBranchInput input);
        Task<UserInformationDto> QuerySwitchTbl();
        Task<UserSessionInfoDto> Session();
        // Task<string> GetHomeCurrency();
        // Task<PagedResultDto<SysUserDtoOutput>> QueryPage(UserQueryInput input);
        // Task<SysUserDtoOutput> Save(SysUserCreateUpdateDtoInput input);
        // Task Delete(long id);
        // Task<UserQueryAllOutput> QueryAll(UserQueryAllInput input);
        // Task<SysUserDtoOutput> Detail(long? id, string pk);
        Task ChangePassword(UserChangePasswordInput input);
        Task ChangeSetting(UserChangeSettingInput input);
    }
}
