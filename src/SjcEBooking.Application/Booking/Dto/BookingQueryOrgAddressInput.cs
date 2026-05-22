using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingQueryOrgAddressInput
    {
        public string query { get; set; }
        /// <summary>
        /// SHIPPER,CONSIGNEE
        /// </summary>
        public string address_type { get; set; }
    }
}