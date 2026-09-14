
namespace SjcEBooking.Application.PartyGroup.Dto
{
    ///<summary>一条完整的两方或三方组关联。</summary>
    public class PartyGroupQueryLinksOutput
    {
        ///<summary>关联标识。</summary>
        public string pk { get; set; }
        ///<summary>agent 组标识。</summary>
        public string agent_group_pk { get; set; }
        ///<summary>agent 组编码。</summary>
        public string agent_group_code { get; set; }
        ///<summary>agent 组说明。</summary>
        public string agent_group_description { get; set; }
        ///<summary>consignee 组标识。</summary>
        public string consignee_group_pk { get; set; }
        ///<summary>consignee 组编码。</summary>
        public string consignee_group_code { get; set; }
        ///<summary>consignee 组说明。</summary>
        public string consignee_group_description { get; set; }
        ///<summary>shipper 组标识。</summary>
        public string shipper_group_pk { get; set; }
        ///<summary>shipper 组编码。</summary>
        public string shipper_group_code { get; set; }
        ///<summary>shipper 组说明。</summary>
        public string shipper_group_description { get; set; }
    }
}
