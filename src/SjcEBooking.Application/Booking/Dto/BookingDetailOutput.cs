using System.Collections.Generic;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingDetailOutput : EbookingBkgBookingDtoOutput
    {
        public JobDocDataDtoOutput doc_data { get; set; }

        public List<PacJobPackingDtoOutput> pac_list { get; set; } = new List<PacJobPackingDtoOutput>();

        public List<PacJobPackingDtoOutput> si_pac_list { get; set; } = new List<PacJobPackingDtoOutput>();

        public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
        public new string shipper_name { get { return shipper?.add_address_name; } }
        public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
        public new string consignee_name { get { return consignee?.add_address_name; } }

        public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
        public string notify_party_name { get { return notify_party?.add_address_name; } }
        public AddJobAddressDtoOutput notify_party2 { get; set; } = new AddJobAddressDtoOutput();
        public string notify_party2_name { get { return notify_party2?.add_address_name; } }

        public AddJobAddressDtoOutput pickup { get; set; } = new AddJobAddressDtoOutput();
        public string pickup_name { get { return pickup?.add_address_name; } }

    }
}
