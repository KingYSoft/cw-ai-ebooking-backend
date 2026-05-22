using System.Collections.Generic;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.Organization.Dto
{
    /// <summary>
    /// Organization 详情输出 DTO（主表 + 子表）
    /// </summary>
    public class OrgQueryDetailOutput : OrgHeaderDtoOutput
    {
        /// <summary>
        /// 财务明细（一对一）
        /// </summary>
        public OrgDetailDtoOutput detail { get; set; }

        /// <summary>
        /// 联系人列表（一对多）
        /// </summary>
        public List<OrgContactDtoOutput> contacts { get; set; }

        /// <summary>
        /// 地址列表（一对多）
        /// </summary>
        public List<OrgAddressDtoOutput> addresses { get; set; }

        /// <summary>
        /// 公司office地址
        /// </summary>
        public OrgAddressDtoOutput ofc_address { get; set; }
    }
}
