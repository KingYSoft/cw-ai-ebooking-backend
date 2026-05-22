using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;
using System.Linq;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingQueryOrgAddressOutput
    {
        public List<BookingQueryOrgAddressDto> list { get; set; } = new List<BookingQueryOrgAddressDto>();
    }
    public class BookingQueryOrgAddressDto : OrgAddressDtoOutput
    {
        public string org_full_name { get; set; }
        public string org_code { get; set; }
        /// <summary>
        /// 使用 org_code
        /// </summary>
        public new string code { get { return org_code; } }
        public new string company_name { get { return org_full_name; } }
        public string contact
        {
            get
            {
                if (contacts.Count > 0)
                {
                    return string.Join(", ", contacts.Select(c => c.contact_name));
                }
                else
                {
                    return string.Empty;
                }
            }
        }
    }
}