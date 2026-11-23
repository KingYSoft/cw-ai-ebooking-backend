using SjcEBooking.Application.Po.Dto;
using System.Collections.Generic;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingOcrNewBookingOutput : EbookingBkgBookingDtoOutput
    {
        public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
        public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
        public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
        public List<PacJobPackingDtoOutput> pac_list { get; set; } = new List<PacJobPackingDtoOutput>();
    }

}
