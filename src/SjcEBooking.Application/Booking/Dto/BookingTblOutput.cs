// using Abp.Application.Services.Dto;
// using SjcEBooking.Application.Po.Dto;
// using System.Collections.Generic;

// namespace SjcEBooking.Application.Booking.Dto
// {
//     public class BookingTblOutput : PagedResultDto<BookingTblOutputDto>
//     {
//     }
//     public class BookingTblOutputDto : BkgBookingDtoOutput
//     {
//         public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
//         public string shipper_name { get; set; }
//         public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
//         public string consignee_name { get; set; }

//         public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
//         public string notify_party_name { get { return notify_party?.add_address_name; } }

//         public AddJobAddressDtoOutput pickup { get; set; } = new AddJobAddressDtoOutput();
//         public string pickup_name { get { return pickup?.add_address_name; } }

//         public AddJobAddressDtoOutput delivery { get; set; } = new AddJobAddressDtoOutput();
//         public string delivery_name { get { return delivery?.add_address_name; } }

//         public List<PacJobPackingDtoOutput> pac_list { get; set; } = new List<PacJobPackingDtoOutput>();

//         public JobJobDtoOutput job { get; set; } = new JobJobDtoOutput();
//     }
// }