
namespace SjcEBooking.Application.PartyGroup.Dto
{
    ///<summary>组内公司列表行。</summary>
    public class PartyGroupQueryOrgMembersOutput
    {
        ///<summary>成员记录标识。</summary>
        public string pk { get; set; }
        ///<summary>公司标识。</summary>
        public string org_header_pk { get; set; }
        ///<summary>公司编码。</summary>
        public string org_code { get; set; }
        ///<summary>公司名称。</summary>
        public string org_full_name { get; set; }
    }
}
