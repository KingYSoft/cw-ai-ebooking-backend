// using Abp.Application.Services.Dto;
// using Abp.Timing;
// using Facade;
// using Microsoft.EntityFrameworkCore;
// using SjcEBooking.Application.News.Dto;
// using SjcEBooking.Application.NoticeTrigger.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Share.App;
// using SjcEBooking.DomainService.Share.Po;
// using SjcEBooking.DomainService.Share.Repositories;
// using SjcEBooking.SqlServer.EntityFrameworkCore.Repositories;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.News
// {
//     public class CompanyNewApplication : SjcEBookingApplicationBase, ICompanyNewApplication
//     {

//         private readonly ISysCompanyAnnouncementRepository _sysCompanyAnnouncementRepository;
//         private readonly IFavMenuRepository _favMenuRepository;

//         private readonly IAppSqlServerRepository _appSqlServerRepository;


//         public CompanyNewApplication(
//             ISysCompanyAnnouncementRepository companyNewApplication, IFavMenuRepository favMenuRepository,
//             IAppSqlServerRepository appSqlServerRepository
//             )
//         {
//             _appSqlServerRepository = appSqlServerRepository;
//             _sysCompanyAnnouncementRepository = companyNewApplication;
//             _favMenuRepository = favMenuRepository;
//         }

//         public async Task<PagedResultDto<SysCompanyAnnouncementDtoOutput>> QueryPage(SysCompanyAnnouncementQueryInput input)
//         {
//             input ??= new SysCompanyAnnouncementQueryInput();
//             input.filters ??= new List<SysCompanyAnnouncementQueryDto>();
//             var query = _sysCompanyAnnouncementRepository.GetAll();

//             foreach (var f in input.filters)
//             {
//                 if (string.IsNullOrWhiteSpace(f.val))
//                     continue;
//                 if (f.key == "an_title")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.an_title == f.val);
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.an_title != f.val);
//                     else if (f.op == "Contain")
//                         query = query.Where(x => x.an_title.Contains(f.val));
//                     else if (f.op == "Not Contain")
//                         query = query.Where(x => !x.an_title.Contains(f.val));
//                 }
//                 if (f.key == "an_status")
//                 {
//                     if (f.op == "Equal")
//                         query = query.Where(x => x.an_status == Convert.ToInt32(f.val));
//                     else if (f.op == "Not Equal")
//                         query = query.Where(x => x.an_status != Convert.ToInt32(f.val));
//                 }
//             }
//             var totalCount = await query.CountAsync();

//             if (!string.IsNullOrWhiteSpace(input.Sorting) && input.Sorting.Contains("DESC", StringComparison.OrdinalIgnoreCase))
//             {
//                 query = query.OrderByDescending(x => x.Id);
//             }
//             else
//             {
//                 query = query.OrderBy(x => x.Id);
//             }

//             var items = query
//                 .Skip(input.SkipCount)
//                 .Take(input.MaxResultCount)
//             .ToList();

//             var dtos = items.Select(x => ObjectMapper.Map<SysCompanyAnnouncementDtoOutput>(x)).ToList();
//             return new PagedResultDto<SysCompanyAnnouncementDtoOutput>
//             {
//                 TotalCount = totalCount,
//                 Items = dtos
//             };
//         }

//         public async Task<SysCompanyAnnouncementDtoOutput> Save(SysCompanyAnnouncementCreateUpdateDtoInput input)
//         {
//             if (input.Id > 0)
//             {
//                 var entity = await _sysCompanyAnnouncementRepository.GetAllReadonly()
//                     .Where(x => x.Id == input.Id)
//                     .FirstOrDefaultAsync();
//                 if (entity == null)
//                     throw new AppException(L("RecordNotFound"));

//                 entity.an_title = input.an_title;
//                 entity.an_content = input.an_content;
//                 entity.an_type = input.an_type;
//                 entity.an_priority = input.an_priority;
//                 entity.an_status = input.an_status;
//                 entity.an_target_audience = input.an_target_audience;
//                 entity.an_target_user_ids = input.an_target_user_ids;
//                 entity.an_publish_time = input.an_publish_time;
//                 entity.an_expire_time = input.an_expire_time;
//                 entity.an_view_count = input.an_view_count;
//                 entity.an_is_top = input.an_is_top;
//                 entity.an_attachment_urls = input.an_attachment_urls;
//                 entity.an_summary = input.an_summary;
//                 entity.an_cover_image = input.an_cover_image;
//                 await _sysCompanyAnnouncementRepository.UpdateAsync(entity);
//                 return ObjectMapper.Map<SysCompanyAnnouncementDtoOutput>(entity);
//             }

//             input.Id = 0;
//             input.pk = null;
//             var newEntity = ObjectMapper.Map<SYS_COMPANY_ANNOUNCEMENT>(input);
//             newEntity.Id = await _sysCompanyAnnouncementRepository.InsertAndGetIdAsync(newEntity);
//             return ObjectMapper.Map<SysCompanyAnnouncementDtoOutput>(newEntity);
//         }


//         public async Task Delete(long id)
//         {
//             var entity = await _sysCompanyAnnouncementRepository.FirstOrDefaultAsync(x => x.Id == id);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             entity.an_status = 0;
//             await _sysCompanyAnnouncementRepository.UpdateAsync(entity);
//         }

//         public async Task Enable(long id)
//         {

//             var entity = await _sysCompanyAnnouncementRepository.FirstOrDefaultAsync(x => x.Id == id);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             entity.an_status = 1;
//             await _sysCompanyAnnouncementRepository.UpdateAsync(entity);
//         }



//         public async Task<List<SysCompanyAnnouncementDtoOutput>> GetCompanyNews()
//         {
//             var output = new List<SysCompanyAnnouncementDtoOutput>();
//             var dp = new Dapper.DynamicParameters();
//             dp.Add("an_expire_time", Clock.Now.ToString("yyyy-MM-dd HH:mm:ss"));
//             var dic_notice_types = await _appSqlServerRepository.QueryAsync<SysCompanyAnnouncementDtoOutput>(@"
// SELECT  TOP 10 *
// FROM
//   [dbo].[sys_company_announcement]
// WHERE
//   an_status = 1
//   AND an_expire_time >= CAST(@an_expire_time as datetime2)", dp);

//             output = dic_notice_types.ToList();
//             return output;
//         }



//         public async Task<List<PubDateOutput>> GetPubDate()
//         {
//             var output = new List<PubDateOutput>();
//             var dp = new Dapper.DynamicParameters();
//             string start_date = DateTime.Now.ToString("yyyy-MM-dd");
//             string end_date = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd");

//             var dic_notice_types = await _appSqlServerRepository.QueryAsync<PubDateOutput>(@"select country_code,
// leave_name,
// local_leave_name,
// pub_date,
// country_name_en
//  from pub_holiday where pub_date>'" + start_date + "' and pub_date<'" + end_date + "'", dp);


//             List<PubDateOutput> lst = dic_notice_types.ToList();
//             foreach (var item in lst)
//             {
//                 item.week = Convert.ToDateTime(item.pub_date).ToString("dddd");
//             }
//             output = lst;
//             return output;
//         }


//         public async Task<List<UserMenuFavOutput>> GetUserFavMenu(long user_id)
//         {
//             var output = new List<UserMenuFavOutput>();
//             var dp = new Dapper.DynamicParameters();

//             var dic_notice_types = await _appSqlServerRepository.QueryAsync<UserMenuFavOutput>(@"SELECT
//   menu_code,
//   sort_order,
//   CreationTime,
//   CreatorUserId
// FROM
//   fav_menu where CreatorUserId=" + user_id + "", dp);

//             output = dic_notice_types.ToList();
//             return output;
//         }


//         /// <summary>
//         /// 添加收藏菜单 主要是保存code
//         /// </summary>
//         /// <param name="user_id"></param>
//         /// <param name="menu_code"></param>
//         /// <returns></returns>
//         /// <exception cref="AppException"></exception>
//         public async Task<FavMenuDtoOutput> SaveUserMenu(long user_id, string menu_code)
//         {
//             if (user_id <= 0)
//             {
//                 throw new AppException(L("RecordNotUserId"));
//             }
//             if (string.IsNullOrEmpty(menu_code))
//             {
//                 throw new AppException(L("RecordNotmenuCode"));
//             }


//             FavMenuCreateUpdateDtoInput fAV_MENU = new FavMenuCreateUpdateDtoInput();

//             //FAV_MENU fAV_MENU = new FAV_MENU();
//             fAV_MENU.menu_code = menu_code;
//             fAV_MENU.sort_order = 1;
//             var newEntity = ObjectMapper.Map<FAV_MENU>(fAV_MENU);
//             newEntity.Id = await _favMenuRepository.InsertAndGetIdAsync(newEntity);

//             return ObjectMapper.Map<FavMenuDtoOutput>(newEntity);
//         }

//         /// <summary>
//         /// 删除收藏菜单
//         /// </summary> 
//         /// <returns></returns>
//         /// <exception cref="AppException"></exception>
//         public async Task DeleteUserMenu(string code, long user_id)
//         {
//             var entity = await _favMenuRepository.FirstOrDefaultAsync(x => x.menu_code == code && x.CreatorUserId == user_id);
//             if (entity == null)
//                 throw new AppException(L("RecordNotFound"));

//             await _favMenuRepository.DeleteAsync(entity);
//         }

//     }
// }
