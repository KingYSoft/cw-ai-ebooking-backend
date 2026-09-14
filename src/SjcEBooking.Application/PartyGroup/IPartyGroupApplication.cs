using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using SjcEBooking.Application.PartyGroup.Dto;
using SjcEBooking.Application.Po.Dto;
namespace SjcEBooking.Application.PartyGroup
{
    ///<summary>独立业务组管理契约。</summary>
    public interface IPartyGroupApplication : ISjcEBookingApplicationBase
    {
        ///<summary>分页查询组。</summary>
        Task<PagedResultDto<PartyGroupQueryPageOutput>> QueryPage(PartyGroupQueryInput input);
        ///<summary>读取资料及版本。</summary>
        Task<PartyGroupDetailOutput> Detail(string pk);
        ///<summary>查询可绑定组。</summary>
        Task<PagedResultDto<PartyGroupQueryPageOutput>> QueryOptions(PartyGroupQueryOptionsInput input);
        // ///<summary>查询公司成员。</summary>
        // Task<PagedResultDto<PartyGroupQueryOrgMembersOutput>> QueryOrgMembers(PartyGroupQueryInput input);
        // ///<summary>查询完整关联行。</summary>
        // Task<PagedResultDto<PartyGroupQueryLinksOutput>> QueryLinks(PartyGroupQueryInput input);

        Task<EbookingPartyGroupDtoOutput> Save(PartyGroupSaveInput input);
    }
}
