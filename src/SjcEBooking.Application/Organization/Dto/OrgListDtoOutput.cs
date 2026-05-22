using System.Collections.Generic;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.Organization.Dto
{
    /// <summary>
    /// Organization 列表输出 DTO（包含地址信息）
    /// </summary>
    public class OrgListDtoOutput : OrgHeaderDtoOutput
    {

        public OrgAddressDtoOutput ofc_address { get; set; } = new OrgAddressDtoOutput();

        /// <summary>
        /// 财务明细（一对一）
        /// </summary>
        public OrgDetailDtoOutput detail { get; set; }

        /// <summary>
        /// 联系人列表（一对多）
        /// </summary>
        public List<OrgContactDtoOutput> contacts { get; set; } = new List<OrgContactDtoOutput>();

        /// <summary>
        /// 地址列表（一对多）
        /// </summary>
        public List<OrgAddressDtoOutput> addresses { get; set; } = new List<OrgAddressDtoOutput>();
    }
}