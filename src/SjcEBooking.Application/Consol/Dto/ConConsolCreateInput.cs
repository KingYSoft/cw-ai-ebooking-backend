// using System.Collections.Generic;
// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.Consol.Dto
// {
//     /// <summary>
//     /// Consol 创建输入 DTO
//     /// </summary>
//     public class ConConsolCreateInput : ConConsolCreateUpdateDtoInput
//     {
//         // ===== 主表字段 =====
//         public string origin { get; set; }
//         public string destination { get; set; }
//         public string etd { get; set; }
//         // ===== 地址 =====
//         public AddJobAddressCreateUpdateDtoInput local_agent { get; set; }
//         public AddJobAddressCreateUpdateDtoInput overseas_agent { get; set; }
//         // ===== 子表 Shipment =====
//         public List<string> shipment_pks { get; set; }

//         public List<RoutingCreateUpdateDtoInput> routing_list { get; set; } = new List<RoutingCreateUpdateDtoInput>();

//         public JobDocDataCreateUpdateDtoInput doc_data { get; set; } = new JobDocDataCreateUpdateDtoInput();

//         public List<CtrContainerCreateUpdateDtoInput> container_list { get; set; } = new List<CtrContainerCreateUpdateDtoInput>();
//     }
// }
