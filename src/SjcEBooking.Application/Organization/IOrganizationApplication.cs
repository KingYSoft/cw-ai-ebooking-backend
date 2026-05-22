using Abp.Application.Services.Dto;
using SjcEBooking.Application.Organization.Dto;
using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Organization
{
    /// <summary>
    /// Organization 应用服务接口
    /// </summary>
    public interface IOrganizationApplication : ISjcEBookingApplicationBase
    {
        /// <summary>
        /// 分页查询 Organization 列表
        /// </summary>
        Task<PagedResultDto<OrgListDtoOutput>> QueryPage(OrgQueryInput input);

        /// <summary>
        /// 根据主键获取 Organization 详情（含子表）
        /// </summary>
        Task<OrgQueryDetailOutput> GetById(long id);

        /// <summary>
        /// 创建或更新 Organization（主表 + 子表一起提交）
        /// </summary>
        Task<OrgCreateOrUpdateOutput> CreateOrUpdate(OrgCreateOrUpdateInput input);

        /// <summary>
        /// 删除 Organization（含子表）
        /// </summary>
        Task Delete(long id);
        Task<OrganizationSaveOrgAddressOutput> SaveOrgAddress(OrganizationSaveOrgAddressInput input);
        Task<OrganizationQueryOrgAddressOutput> QueryOrgAddress(OrganizationQueryOrgAddressInput input);
        Task<OrganizationQueryCarrierOutput> QueryCarrier(OrganizationQueryCarrierInput input);
    }
}
