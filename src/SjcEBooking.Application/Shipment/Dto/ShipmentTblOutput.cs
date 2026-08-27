// using Abp.Application.Services.Dto;
// using SjcEBooking.Application.Po.Dto;
// using System.Collections.Generic;


// namespace SjcEBooking.Application.Shipment.Dto
// {
//     public class ShipmentTblOutput : PagedResultDto<ShipmentTblOutputDto>
//     {
//     }

//     public class ShipmentTblOutputDto : ShpShipmentDtoOutput
//     {
//         public AddJobAddressDtoOutput shipper { get; set; } = new AddJobAddressDtoOutput();
//         public string shipper_name { get; set; }
//         public AddJobAddressDtoOutput consignee { get; set; } = new AddJobAddressDtoOutput();
//         public string consignee_name { get; set; }

//         public AddJobAddressDtoOutput notify_party { get; set; } = new AddJobAddressDtoOutput();
//         public string notify_party_name { get { return notify_party?.add_address_name; } }
//         public AddJobAddressDtoOutput notify_party2 { get; set; } = new AddJobAddressDtoOutput();
//         public string notify_party2_name { get { return notify_party2?.add_address_name; } }
//         public AddJobAddressDtoOutput pickup { get; set; } = new AddJobAddressDtoOutput();
//         public string pickup_name { get { return pickup?.add_address_name; } }
//         public AddJobAddressDtoOutput delivery { get; set; } = new AddJobAddressDtoOutput();
//         public string delivery_name { get { return delivery?.add_address_name; } }

//         public List<PacJobPackingDtoOutput> pac_list { get; set; } = new List<PacJobPackingDtoOutput>();
//         public List<JobPoDtoOutput> po_lines_list { get; set; } = new List<JobPoDtoOutput>();
//         public List<JobNotesDtoOutput> notes_list { get; set; } = new List<JobNotesDtoOutput>();
//         public JobDocDataDtoOutput doc_data { get; set; } = new JobDocDataDtoOutput();
//         public List<JobDocDataDtoOutput> doc_data_list { get; set; } = new List<JobDocDataDtoOutput>();
//         public ShipmentTblConConsolDto consol { get; set; } = new ShipmentTblConConsolDto();

//         public JobJobDtoOutput job { get; set; } = new JobJobDtoOutput();
//         public string job_status
//         {
//             get
//             {
//                 if (string.IsNullOrWhiteSpace(job?.job_status))
//                 {
//                     return "WRK";
//                 }
//                 else
//                 {
//                     return job.job_status;
//                 }
//             }
//         }
//     }

//     public class ShipmentTblConConsolDto : ConConsolDtoOutput
//     {
//         public string shipment_pk { get; set; }

//         /// <summary>
//         ///  Local Agent  
//         /// </summary>
//         public AddJobAddressDtoOutput local_agent { get; set; } = new AddJobAddressDtoOutput();

//         /// <summary>
//         /// Overseas Agent
//         /// </summary>
//         public AddJobAddressDtoOutput overseas_agent { get; set; } = new AddJobAddressDtoOutput();

//         public List<RoutingDtoOutput> routing_list { get; set; } = new List<RoutingDtoOutput>();
//         public List<CtrContainerDtoOutput> container_list { get; set; } = new List<CtrContainerDtoOutput>();
//     }
// }
