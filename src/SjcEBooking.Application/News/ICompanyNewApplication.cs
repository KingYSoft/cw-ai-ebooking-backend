// using Abp.Application.Services.Dto;
// using SjcEBooking.Application.News.Dto;
// using SjcEBooking.Application.Po.Dto;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.News
// {
//     public interface ICompanyNewApplication : ISjcEBookingApplicationBase
//     {

//         Task<PagedResultDto<SysCompanyAnnouncementDtoOutput>> QueryPage(SysCompanyAnnouncementQueryInput input);

//         Task<SysCompanyAnnouncementDtoOutput> Save(SysCompanyAnnouncementCreateUpdateDtoInput input);

//         Task Delete(long id);


//         Task Enable(long id);
//         Task<List<SysCompanyAnnouncementDtoOutput>> GetCompanyNews();


//         Task<List<PubDateOutput>> GetPubDate();


//         Task<List<UserMenuFavOutput>> GetUserFavMenu(long user_id);


//         Task<FavMenuDtoOutput> SaveUserMenu(long user_id, string menu_code);



//         Task DeleteUserMenu(string code, long user_id);

//     }
// }
