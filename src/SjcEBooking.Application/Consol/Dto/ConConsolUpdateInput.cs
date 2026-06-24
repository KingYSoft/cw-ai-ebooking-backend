// using System.Collections.Generic;
// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.Consol.Dto
// {
//     /// <summary>
//     /// Consol 更新输入 DTO
//     /// </summary>
//     public class ConConsolUpdateInput : ConConsolCreateUpdateDtoInput
//     {
//         public AddJobAddressCreateUpdateDtoInput local_agent { get; set; }
//         public AddJobAddressCreateUpdateDtoInput overseas_agent { get; set; }
//         public List<string> shipment_pks { get; set; }
//         public List<RoutingCreateUpdateDtoInput> routing_list { get; set; } = new List<RoutingCreateUpdateDtoInput>();

//         public JobDocDataCreateUpdateDtoInput doc_data { get; set; } = new JobDocDataCreateUpdateDtoInput();
//         public List<CtrContainerCreateUpdateDtoInput> container_list { get; set; } = new List<CtrContainerCreateUpdateDtoInput>();
//     }
// }