using Abp.Runtime.Security;
using Facade.AspNetCore.Mvc.Authorization;
// using Facade.AspNetCore.Zero;
using Facade.Core.Web;
using SjcEBooking.Application;
using SjcEBooking.Application.User;
using SjcEBooking.Application.User.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Web.Core.Authentication.JwtBearer;
using SjcEBooking.Web.Core.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Facade;
using Abp.Application.Services.Dto;
using SjcEBooking.DomainService.Share;
using SjcEBooking.DomainService.Authorization.Session.Dto;
using SjcEBooking.DomainService.Authorization.User.Dto;
using Abp.Auditing;
using SjcEBooking.Web.Core.Filters;
using Abp.Runtime.Caching;
using SjcEBooking.DomainService.Authorization;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("user")]
    public class UserController : SjcEBookingControllerBase
    {
        private readonly IUserApplication _userApplication;
        private readonly ITokenAuthManager _tokenAuthManager;
        private readonly TokenAuthConfiguration _configuration;
        private readonly ICacheManager _cacheManager;
        public UserController(IUserApplication userApplication,
            ITokenAuthManager tokenAuthManager,
            TokenAuthConfiguration configuration,
            ICacheManager cacheManager)
        {
            _userApplication = userApplication;
            _tokenAuthManager = tokenAuthManager;
            _configuration = configuration;
            _cacheManager = cacheManager;
        }

        #region login
        [HttpPost]
        [NoToken]
        [Route("login")]
        [DisableAuditing]
        public async Task<JsonResponse<UserLoginOutput>> Login([Required][FromBody] UserLoginInput input)
        {
            var u = await _userApplication.Login(input);
            var tokenResult = await _tokenAuthManager.CreateForLoginAsync(u);
            _cacheManager.GetUserSessionInfoCache().Clear();
            _cacheManager.GetUserPermissionCache().Clear();
            return new JsonResponse<UserLoginOutput>
            {
                Data = new UserLoginOutput
                {

                    access_token = tokenResult.AccessToken,
                    refresh_token = tokenResult.RefreshToken,
                    expires_in = tokenResult.ExpiresIn,
                    refresh_expires_in = tokenResult.RefreshExpiresIn,
                    email_address = u.email_address,
                    full_name = u.full_name,
                    login_name = u.login_name
                }
            };
        }
        // private ClaimsIdentity CreateClaimsIdentity(string userId, string userName,
        //     string tenantId, string org_header_pk)
        // {
        //     var claims = new List<Claim>
        //     {
        //         new Claim(AbpClaimTypes.UserId, userId),
        //         new Claim(AbpClaimTypes.UserName, string.IsNullOrWhiteSpace(userName) ? string.Empty : userName),
        //         new Claim(AbpClaimTypes.TenantId, tenantId),
        //         new Claim(SjcEBookingClaimTypes.ORG_HEADER_PK, org_header_pk),
        //     };
        //     var claimsIdentity = new ClaimsIdentity(claims);
        //     var principal = new ClaimsPrincipal(claimsIdentity);

        //     var identity = principal.Identity as ClaimsIdentity;
        //     return identity;
        // }

        // private string CreateAccessToken(IEnumerable<Claim> claims, TimeSpan? expiration = null)
        // {
        //     var now = DateTime.UtcNow;

        //     var jwtSecurityToken = new JwtSecurityToken(
        //         issuer: _configuration.Issuer,
        //         audience: _configuration.Audience,
        //         claims: claims,
        //         notBefore: now,
        //         expires: now.Add(expiration ?? _configuration.Expiration),
        //         signingCredentials: _configuration.SigningCredentials
        //     );

        //     return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
        // }

        // private static List<Claim> CreateJwtClaims(ClaimsIdentity identity)
        // {
        //     var claims = identity.Claims.ToList();
        //     var nameIdClaim = claims.First(c => c.Type == ClaimTypes.NameIdentifier);

        //     // Specifically add the jti (random nonce), iat (issued timestamp), and sub (subject/user) claims.
        //     claims.AddRange(new[]
        //     {
        //         new Claim(JwtRegisteredClaimNames.Sub, nameIdClaim.Value),
        //         new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        //         new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.Now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        //     });

        //     return claims;
        // }

        // private string GetEncrpyedAccessToken(string accessToken)
        // {
        //     return SimpleStringCipher.Instance.Encrypt(accessToken, AppConsts.DefaultPassPhrase);
        // }

        // [HttpPost]
        // [Route("switch-branch")]
        // public async Task<JsonResponse<UserSwitchBranchOutput>> SwitchBranch([FromBody] UserSwitchBranchInput input)
        // {
        //     var u = await _userApplication.SwitchBranch(input);
        //     var identity = CreateClaimsIdentity($"{u.Id}", u.full_name, "0",
        //         u.current_login_company_pk, u.current_login_branch_pk, u.current_login_dept_pk);
        //     var accessToken = GetEncrpyedAccessToken(CreateAccessToken(CreateJwtClaims(identity)));

        //     return new JsonResponse<UserSwitchBranchOutput>
        //     {
        //         Data = new UserSwitchBranchOutput
        //         {
        //             access_token = accessToken,
        //         }
        //     };
        // }
        // [Route("query-switch-tbl")]
        // [HttpGet]
        // public async Task<JsonResponse<UserInformationDto>> QuerySwitchTbl()
        // {
        //     return new JsonResponse<UserInformationDto>
        //     {
        //         Data = await _userApplication.QuerySwitchTbl()
        //     };
        // }
        [HttpPost]
        [NoToken]
        [Route("refresh-token")]
        [DisableAuditing]
        public async Task<JsonResponse<UserSwitchBranchOutput>> RefreshToken([Required][FromBody] UserRefreshTokenInput input)
        {
            TokenAuthResult tokenResult;
            try
            {
                // 刷新接口只负责尝试换新 token；任何异常都不能透出给前端。
                tokenResult = await _tokenAuthManager.RefreshAsync(input);
            }
            catch
            {
                // 按前端约定，刷新失败统一返回 401，让全局重新登录弹框接管。
                return new JsonResponse<UserSwitchBranchOutput>(401, "Login is invalid, please login again.");
            }

            if (tokenResult == null || string.IsNullOrWhiteSpace(tokenResult.AccessToken))
            {
                // 即使没有异常，只要没拿到正确 token，也统一要求前端重新登录。
                return new JsonResponse<UserSwitchBranchOutput>(401, "Login is invalid, please login again.");
            }

            return new JsonResponse<UserSwitchBranchOutput>
            {
                Data = new UserSwitchBranchOutput
                {
                    access_token = tokenResult.AccessToken,
                    refresh_token = tokenResult.RefreshToken,
                    expires_in = tokenResult.ExpiresIn,
                    refresh_expires_in = tokenResult.RefreshExpiresIn,
                }
            };
        }
        [HttpPost]
        [NoToken]
        [Route("logout")]
        [DisableAuditing]
        public async Task<JsonResponse> Logout([FromBody] UserLogoutInput input)
        {
            try
            {
                // 登出只做 refresh token 撤销，失败也静默处理，避免登出接口抛异常影响前端流程。
                await _tokenAuthManager.RevokeAsync(input?.refresh_token);
            }
            catch
            {
                // 用户要求登出接口全部静默处理，这里不返回任何失败信息。
            }

            return new JsonResponse();
        }
        #endregion

        [Route("session")]
        [HttpGet]
        public async Task<JsonResponse<UserSessionInfoDto>> Session()
        {
            return new JsonResponse<UserSessionInfoDto>()
            {
                Data = await _userApplication.Session()
            };
        }

        [Route("change-password")]
        [HttpPost]
        public async Task<JsonResponse> ChangePassword([Required][FromBody] UserChangePasswordInput input)
        {
            await _userApplication.ChangePassword(input);
            return new JsonResponse();
        }


        /// <summary>
        /// 分页查询 ebooking 用户列表
        /// </summary>
        [HttpGet]
        [Route("query-page")]
        public async Task<JsonResponse<PagedResultDto<EbookingSysUserDtoOutput>>> QueryPage([FromQuery] UserQueryInput input)
        {
            var data = await _userApplication.QueryPage(input);
            return new JsonResponse<PagedResultDto<EbookingSysUserDtoOutput>>
            {
                Data = data
            };
        }

        /// <summary>
        /// 查询仓库部门列表
        /// </summary>
        [HttpGet]
        [Route("query-warehouse-list")]
        public async Task<JsonResponse<List<SysDeptDtoOutput>>> QueryWarehouseList()
        {
            return new JsonResponse<List<SysDeptDtoOutput>>
            {
                Data = await _userApplication.QueryWarehouseList()
            };
        }

        /// <summary>
        /// 创建或更新
        /// </summary>
        [HttpPost]
        [Route("save")]
        public async Task<JsonResponse<UserSaveOutput>> Save([FromBody] UserSaveInput input)
        {
            var data = await _userApplication.Save(input);
            return new JsonResponse<UserSaveOutput>
            {
                Data = data
            };
        }

        // /// <summary>
        // /// 删除用户（根据 ID）        
        // /// </summary>
        // [Route("delete/{id}")]
        // [HttpPost]
        // public async Task<JsonResponse> Delete([Required] long id)
        // {
        //     await _userApplication.Delete(id);
        //     return new JsonResponse();
        // }


        [HttpGet]
        [Route("query-org-header")]
        public async Task<JsonResponse<UserQueryOrgHeaderOutput>> QueryOrgHeader([FromQuery] UserQueryOrgHeaderInput input)
        {
            return new JsonResponse<UserQueryOrgHeaderOutput>
            {
                Data = await _userApplication.QueryOrgHeader(input)
            };
        }

        /// <summary>
        /// 根据PK获取用户详情
        /// </summary>
        [HttpGet]
        [Route("detail")]
        public async Task<JsonResponse<UserDetailOutput>> Detail([FromQuery] string pk)
        {
            return new JsonResponse<UserDetailOutput>
            {
                Data = await _userApplication.Detail(pk)
            };
        }

        [HttpPost]
        [Route("change-setting")]
        [Debounce]
        [NoToken]
        public async Task<JsonResponse> ChangeSetting([Required][FromBody] UserChangeSettingInput input)
        {
            await _userApplication.ChangeSetting(input);
            return new JsonResponse();
        }
    }
}


