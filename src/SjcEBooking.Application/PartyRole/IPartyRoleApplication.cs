using Abp.Application.Services.Dto;
using SjcEBooking.Application.PartyRole.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.Application.PartyRole
{
    public interface IPartyRoleApplication : ISjcEBookingApplicationBase
    {
        Task<PagedResultDto<PartyRoleQueryOutput>> QueryPage(PartyRoleQueryInput input);
        Task<PartyRoleDetailOutput> Detail(string pk);
        Task<PartyRoleSaveOutput> Save(PartyRoleSaveInput input);
        Task Delete(PartyRoleDeleteInput input);
    }
}
