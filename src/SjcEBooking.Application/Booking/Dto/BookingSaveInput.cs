using System.Collections.Generic;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.Booking.Dto
{
    public class BookingSaveInput : EbookingBkgBookingCreateUpdateDtoInput
    {
        public List<PacJobPackingCreateUpdateDtoInput> pac_list { get; set; } = new List<PacJobPackingCreateUpdateDtoInput>();
        public List<PacJobPackingCreateUpdateDtoInput> si_pac_list { get; set; }
        public AddJobAddressCreateUpdateDtoInput shipper { get; set; } = new AddJobAddressCreateUpdateDtoInput();
        public AddJobAddressCreateUpdateDtoInput consignee { get; set; } = new AddJobAddressCreateUpdateDtoInput();
        public AddJobAddressCreateUpdateDtoInput notify_party { get; set; } = new AddJobAddressCreateUpdateDtoInput();
        public AddJobAddressCreateUpdateDtoInput notify_party2 { get; set; } = new AddJobAddressCreateUpdateDtoInput();
        public AddJobAddressCreateUpdateDtoInput pickup { get; set; } = new AddJobAddressCreateUpdateDtoInput();
        public JobDocDataCreateUpdateDtoInput doc_data { get; set; }
    }
}
