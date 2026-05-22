using System.Collections.Generic;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.Organization.Dto
{
    /// <summary>
    /// Organization 创建/修改输入 DTO（主表 + 子表一起提交）
    /// </summary>
    public class OrgCreateOrUpdateInput : OrgHeaderCreateUpdateDtoInput
    {
        /// <summary>
        /// 财务明细（一对一）
        /// </summary>
        public OrgDetailCreateUpdateDtoInput detail { get; set; }

        /// <summary>
        /// 联系人列表（一对多）
        /// </summary>
        public List<OrgContactCreateUpdateDtoInput> contacts { get; set; }

        /// <summary>
        /// 地址列表（一对多）
        /// </summary>
        public List<OrgAddressCreateUpdateDtoInput> addresses { get; set; }
        /// <summary>
        /// office address
        /// </summary>
        public OrgAddressCreateUpdateDtoInput ofc_address { get; set; }
    }
}
