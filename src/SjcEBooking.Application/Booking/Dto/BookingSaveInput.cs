// using System.Collections.Generic;
// using Abp.AutoMapper;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.DomainService.Share.Po;

// namespace SjcEBooking.Application.Booking.Dto
// {
//     [AutoMapTo(typeof(BKG_BOOKING))]
//     public class BookingSaveInput : BkgBookingCreateUpdateDtoInput
//     {
//         public AddJobAddressCreateUpdateDtoInput shipper { get; set; } = new AddJobAddressCreateUpdateDtoInput();
//         public AddJobAddressCreateUpdateDtoInput consignee { get; set; } = new AddJobAddressCreateUpdateDtoInput();
//         public AddJobAddressCreateUpdateDtoInput notify_party { get; set; } = new AddJobAddressCreateUpdateDtoInput();
//         public AddJobAddressCreateUpdateDtoInput pickup { get; set; } = new AddJobAddressCreateUpdateDtoInput();
//         public AddJobAddressCreateUpdateDtoInput delivery { get; set; } = new AddJobAddressCreateUpdateDtoInput();

//         public List<PacJobPackingCreateUpdateDtoInput> pac_list { get; set; } = new List<PacJobPackingCreateUpdateDtoInput>();
//         public JobJobCreateUpdateDtoInput job { get; set; } = new JobJobCreateUpdateDtoInput();

//     }

//     public class BookingSaveContainerInput : CtrContainerCreateUpdateDtoInput
//     {
//         // public string pac_commodity { get; set; }
//         // public decimal? pac_gross_weight { get; set; }
//         // public decimal? pac_actual_volume { get; set; }
//         // public int? pac_package_count { get; set; }
//         // public string pac_pack_type { get; set; }
//         // public string pac_description { get; set; }
//     }
// }
