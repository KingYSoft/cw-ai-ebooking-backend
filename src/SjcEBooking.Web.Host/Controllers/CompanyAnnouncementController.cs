// using Abp.Application.Services.Dto;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.News;
// using SjcEBooking.Application.News.Dto;
// using SjcEBooking.Application.NoticeTrigger;
// using SjcEBooking.Application.NoticeTrigger.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.VoyageTrack;
// using SjcEBooking.Application.VoyageTrack.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using System.Collections.Generic;
// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     public class CompanyAnnouncementController : SjcEBookingControllerBase
//     {
//         private readonly ICompanyNewApplication _companyNewApplication;


//         public CompanyAnnouncementController(ICompanyNewApplication companyNewApplication)
//         {
//             _companyNewApplication = companyNewApplication;
//         }

//         /// <summary>
//         /// 查询列表
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("query-page")]
//         public async Task<JsonResponse<PagedResultDto<SysCompanyAnnouncementDtoOutput>>> QueryPage([FromQuery] SysCompanyAnnouncementQueryInput input)
//         {
//             var data = await _companyNewApplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<SysCompanyAnnouncementDtoOutput>>
//             {
//                 Data = data
//             };
//         }

//         /// <summary>
//         /// 创建或更新
//         /// </summary>
//         [HttpPost]
//         [Route("save")]
//         public async Task<JsonResponse<SysCompanyAnnouncementDtoOutput>> Save([FromBody] SysCompanyAnnouncementCreateUpdateDtoInput input)
//         {
//             var data = await _companyNewApplication.Save(input);
//             return new JsonResponse<SysCompanyAnnouncementDtoOutput>
//             {
//                 Data = data
//             };
//         }


//         /// <summary>
//         /// 禁用公告
//         /// </summary>
//         [Route("delete/{id}")]
//         [HttpPost]
//         public async Task<JsonResponse> Delete([Required] long id)
//         {
//             await _companyNewApplication.Delete(id);
//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 启用公告
//         /// </summary>
//         [Route("Enable/{id}")]
//         [HttpPost]
//         public async Task<JsonResponse> Enable([Required] long id)
//         {
//             await _companyNewApplication.Enable(id);
//             return new JsonResponse();
//         }



//         /// <summary>
//         /// 首页查新闻公告
//         /// </summary>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("GetCompanyNews")]
//         public async Task<JsonResponse<List<SysCompanyAnnouncementDtoOutput>>> GetCompanyNews()
//         {
//             var data = await _companyNewApplication.GetCompanyNews();
//             return new JsonResponse<List<SysCompanyAnnouncementDtoOutput>>
//             {
//                 Data = data
//             };

//         }
//         /// <summary>
//         /// 首页查询公告假期
//         /// </summary>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("GetPubDate")]
//         public async Task<JsonResponse<List<PubDateOutput>>> GetPubDate()
//         {
//             var data = await _companyNewApplication.GetPubDate();
//             return new JsonResponse<List<PubDateOutput>>
//             {
//                 Data = data
//             };

//         }

//         /// <summary>
//         /// 查询收藏的菜单   
//         /// </summary>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("GetUserFavMenu")]
//         public async Task<JsonResponse<List<UserMenuFavOutput>>> GetUserFavMenu()
//         {
//             long user_id = AbpSession.UserId ?? 0;
//             var data = await _companyNewApplication.GetUserFavMenu(user_id);
//             return new JsonResponse<List<UserMenuFavOutput>>
//             {
//                 Data = data
//             };

//         }


//         /// <summary>
//         /// 创建 用户的收藏菜单
//         /// </summary>
//         [HttpPost]
//         [Route("SaveUserMenu/{menu_code}")]
//         public async Task<JsonResponse<FavMenuDtoOutput>> SaveUserMenu([Required] string menu_code)
//         {
//             long user_id = AbpSession.UserId ?? 0;
//             var data = await _companyNewApplication.SaveUserMenu(user_id, menu_code);
//             return new JsonResponse<FavMenuDtoOutput>
//             {
//                 Data = data
//             };
//         }


//         /// <summary>
//         /// 删除用户的收藏
//         /// </summary>
//         [Route("DeleteUserMenu/{code}")]
//         [HttpPost]
//         public async Task<JsonResponse> DeleteUserMenu([Required] string code)
//         {
//             long user_id = AbpSession.UserId ?? 0;
//             await _companyNewApplication.DeleteUserMenu(code, user_id);
//             return new JsonResponse();
//         }

//     }
// }
