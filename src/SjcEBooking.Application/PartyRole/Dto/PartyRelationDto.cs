namespace SjcEBooking.Application.PartyRole.Dto
{
    public class PartyRelationDto
    {
        public string pk { get; set; }
        public string agent_org_header_pk { get; set; }
        public string consignee_org_header_pk { get; set; }
        public string shipper_org_header_pk { get; set; }
        public string agent_org_code { get; set; }
        public string agent_org_name { get; set; }
        public string consignee_org_code { get; set; }
        public string consignee_org_name { get; set; }
        public string shipper_org_code { get; set; }
        public string shipper_org_name { get; set; }
    }
}
