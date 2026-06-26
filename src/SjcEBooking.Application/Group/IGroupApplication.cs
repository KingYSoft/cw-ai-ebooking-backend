using Abp.Application.Services.Dto;
using SjcEBooking.Application.Group.Dto;
using SjcEBooking.Application.Po.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Group
{
    public interface IGroupApplication : ISjcEBookingApplicationBase
    {
        Task<PagedResultDto<EbookingSysGroupDtoOutput>> QueryPage(GroupQueryInput input);
        Task<GroupDetailOutput> Detail(string pk);
        Task<GroupSaveOutput> Save(GroupSaveInput input);
        Task<GroupAllPermissionOutput> AllPermission();
    }
}
