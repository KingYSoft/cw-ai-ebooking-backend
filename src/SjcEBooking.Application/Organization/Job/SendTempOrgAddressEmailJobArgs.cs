namespace SjcEBooking.Application.Organization.Job
{
    public class SendTempOrgAddressEmailJobArgs
    {
        public string org_pk { get; set; }
        public string org_code { get; set; }
        public string company_name { get; set; }
        public string address_type { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string address3 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string postal_code { get; set; }
        public string country_code { get; set; }
        public string contact { get; set; }
        public string phone { get; set; }
        public string fax { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string port_code { get; set; }
    }
}
