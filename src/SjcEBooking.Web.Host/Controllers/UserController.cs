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

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("user")]
    public class UserController : SjcEBookingControllerBase
    {
        private readonly IUserApplication _userApplication;
        // private readonly IFacadeLoginManager _facadeLoginManager;
        private readonly TokenAuthConfiguration _configuration;
        public UserController(IUserApplication userApplication,
        //  IFacadeLoginManager facadeLoginManager, 
         TokenAuthConfiguration configuration)
        {
            _userApplication = userApplication;
            // _facadeLoginManager = facadeLoginManager;
            _configuration = configuration;
        }

        #region login
        [HttpPost]
        [NoToken]
        [Route("login")]
        [DisableAuditing]
        public async Task<JsonResponse<UserLoginOutput>> Login([Required][FromBody] UserLoginInput input)
        {

            // if ((input.email == "admin" && input.password == "123456")
            // || (input.email == "sjcadmin" && input.password == "Project@2026!"))
            // var u = await _userApplication.Login(input);
            // var identity = CreateClaimsIdentity($"{u.Id}", u.full_name, string.Empty,
            //     u.current_login_company_pk, u.current_login_branch_pk, u.current_login_dept_pk);
            if ((input.email == "admin" && input.password == "123456")
            || (input.email == "sjcadmin" && input.password == "1@3456!"))
            {
                var identity = CreateClaimsIdentity($"1", "Admin", "2", "company_pk", "branch_pk", "dept_pk");
                var accessToken = GetEncrpyedAccessToken(CreateAccessToken(CreateJwtClaims(identity)));
                return new JsonResponse<UserLoginOutput>
                {
                    Data = new UserLoginOutput
                    {
                        access_token = accessToken,
                        // email_address = u.email_address,
                        // full_name = u.full_name,
                        // login_name = u.login_name
                        email_address = "admin",
                        full_name = "admin",
                        login_name = "admin"
                    }
                };
            }
            else
            {
                throw new AppException("User or Password error.");
            }
        }
        private ClaimsIdentity CreateClaimsIdentity(string userId, string userName,
            string tenantId, string cPK, string bPK, string dPK)
        {
            var claims = new List<Claim>
            {
                new Claim(AbpClaimTypes.UserId, userId),
                new Claim(AbpClaimTypes.UserName, string.IsNullOrWhiteSpace(userName) ? string.Empty : userName),
                new Claim(AbpClaimTypes.TenantId, tenantId),
                new Claim(SjcEBookingClaimTypes.CompanyPK, string.IsNullOrWhiteSpace(cPK) ? string.Empty : cPK),
                new Claim(SjcEBookingClaimTypes.BranchPK, string.IsNullOrWhiteSpace(bPK) ? string.Empty : bPK),
                new Claim(SjcEBookingClaimTypes.DeptPK, string.IsNullOrWhiteSpace(dPK) ? string.Empty : dPK),
            };
            var claimsIdentity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(claimsIdentity);

            var identity = principal.Identity as ClaimsIdentity;
            return identity;
        }

        private string CreateAccessToken(IEnumerable<Claim> claims, TimeSpan? expiration = null)
        {
            var now = DateTime.UtcNow;

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _configuration.Issuer,
                audience: _configuration.Audience,
                claims: claims,
                notBefore: now,
                expires: now.Add(expiration ?? _configuration.Expiration),
                signingCredentials: _configuration.SigningCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
        }

        private static List<Claim> CreateJwtClaims(ClaimsIdentity identity)
        {
            var claims = identity.Claims.ToList();
            var nameIdClaim = claims.First(c => c.Type == ClaimTypes.NameIdentifier);

            // Specifically add the jti (random nonce), iat (issued timestamp), and sub (subject/user) claims.
            claims.AddRange(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, nameIdClaim.Value),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.Now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
            });

            return claims;
        }

        private string GetEncrpyedAccessToken(string accessToken)
        {
            return SimpleStringCipher.Instance.Encrypt(accessToken, AppConsts.DefaultPassPhrase);
        }

        [HttpPost]
        [Route("switch-branch")]
        public async Task<JsonResponse<UserSwitchBranchOutput>> SwitchBranch([FromBody] UserSwitchBranchInput input)
        {
            var u = await _userApplication.SwitchBranch(input);
            var identity = CreateClaimsIdentity($"{u.Id}", u.full_name, "0",
                u.current_login_company_pk, u.current_login_branch_pk, u.current_login_dept_pk);
            var accessToken = GetEncrpyedAccessToken(CreateAccessToken(CreateJwtClaims(identity)));

            return new JsonResponse<UserSwitchBranchOutput>
            {
                Data = new UserSwitchBranchOutput
                {
                    access_token = accessToken,
                }
            };
        }
        [Route("query-switch-tbl")]
        [HttpGet]
        public async Task<JsonResponse<UserInformationDto>> QuerySwitchTbl()
        {
            return new JsonResponse<UserInformationDto>
            {
                Data = await _userApplication.QuerySwitchTbl()
            };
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
        // [Route("change-password")]
        // [HttpPost]
        // public async Task<JsonResponse> ChangePassword([Required][FromBody] UserChangePasswordInput input)
        // {
        //     await _userApplication.ChangePassword(input);
        //     return new JsonResponse();
        // }


        // /// <summary>
        // /// 分页查询用户列表
        // /// </summary>
        // [HttpGet]
        // [Route("query-page")]
        // public async Task<JsonResponse<PagedResultDto<SysUserDtoOutput>>> QueryPage([FromQuery] UserQueryInput input)
        // {
        //     var data = await _userApplication.QueryPage(input);
        //     return new JsonResponse<PagedResultDto<SysUserDtoOutput>>
        //     {
        //         Data = data
        //     };
        // }

        // /// <summary>
        // /// 创建或更新
        // /// </summary>
        // [HttpPost]
        // [Route("save")]
        // public async Task<JsonResponse<SysUserDtoOutput>> Save([FromBody] SysUserCreateUpdateDtoInput input)
        // {
        //     var data = await _userApplication.Save(input);
        //     return new JsonResponse<SysUserDtoOutput>
        //     {
        //         Data = data
        //     };
        // }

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
        [Route("query-all")]
        public async Task<JsonResponse<UserQueryAllOutput>> QueryAll([FromQuery] UserQueryAllInput input)
        {
            return new JsonResponse<UserQueryAllOutput>
            {
                Data = await _userApplication.QueryAll(input)
            };
        }

        /// <summary>
        /// 根据ID或PK获取用户详情
        /// </summary>
        [HttpGet]
        [Route("detail")]
        public async Task<JsonResponse<SysUserDtoOutput>> Detail([FromQuery] long? id, [FromQuery] string pk)
        {
            return new JsonResponse<SysUserDtoOutput>
            {
                Data = await _userApplication.Detail(id, pk)
            };
        }

        [HttpGet]
        [Route("home-currency")]
        public async Task<JsonResponse<string>> GetHomeCurrency()
        {
            return new JsonResponse<string>
            {
                Data = await _userApplication.GetHomeCurrency()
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


