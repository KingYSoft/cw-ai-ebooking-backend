using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.PartyGroup;
using SjcEBooking.Application.PartyGroup.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.Web.Core.Controllers;
namespace SjcEBooking.Web.Host.Controllers
{
    ///<summary>业务组管理入口。</summary>
    [Route("party-group")]
    public class PartyGroupController : SjcEBookingControllerBase
    {
        private readonly IPartyGroupApplication _application;
        ///<summary>初始化控制器。</summary>
        public PartyGroupController(IPartyGroupApplication application)
        {
            _application = application;
        }
        ///<summary>query-page。</summary>
        [HttpPost("query-page")]
        public async Task<JsonResponse<PagedResultDto<PartyGroupQueryPageOutput>>> QueryPage([FromBody] PartyGroupQueryInput input) =>
            new JsonResponse<PagedResultDto<PartyGroupQueryPageOutput>>
            {
                Data = await _application.QueryPage(input)
            };
        ///<summary>detail。</summary>
        [HttpGet("detail")]
        public async Task<JsonResponse<PartyGroupDetailOutput>> Detail([FromQuery] string pk) =>
            new JsonResponse<PartyGroupDetailOutput> { Data = await _application.Detail(pk) };
        ///<summary>query-options。</summary>
        [HttpGet("query-options")]
        public async Task<JsonResponse<PagedResultDto<PartyGroupQueryPageOutput>>> QueryOptions([FromQuery] PartyGroupQueryOptionsInput input) =>
            new JsonResponse<PagedResultDto<PartyGroupQueryPageOutput>>
            {
                Data = await _application.QueryOptions(input)
            };
        // ///<summary>query-org-members。</summary>
        // [HttpGet("query-org-members")]
        // public async Task<JsonResponse<PagedResultDto<PartyGroupQueryOrgMembersOutput>>> QueryOrgMembers([FromQuery] PartyGroupQueryInput input) =>
        //     new JsonResponse<PagedResultDto<PartyGroupQueryOrgMembersOutput>> { Data = await _application.QueryOrgMembers(input) };
        // ///<summary>query-links。</summary>
        // [HttpGet("query-links")]
        // public async Task<JsonResponse<PagedResultDto<PartyGroupQueryLinksOutput>>> QueryLinks([FromQuery] PartyGroupQueryInput input) =>
        //     new JsonResponse<PagedResultDto<PartyGroupQueryLinksOutput>> { Data = await _application.QueryLinks(input) };
        ///<summary>save。</summary>
        [HttpPost("save")]
        public async Task<JsonResponse<EbookingPartyGroupDtoOutput>> Save([FromBody] PartyGroupSaveInput input)
        {
            return new JsonResponse<EbookingPartyGroupDtoOutput>()
            {
                Data = await _application.Save(input)
            };
        }
    }
}
