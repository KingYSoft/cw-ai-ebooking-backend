// using System.Collections.Generic;
// using SjcEBooking.Application.Consol.Dto;
// using SjcEBooking.Application.Po.Dto;

// namespace SjcEBooking.Application.Consol;

// /// <summary>
// /// 封装返回前端
// /// </summary>
// public class ConConsolQueryDtoOutput : ConConsolDtoOutput
// {
//     //主表信息 + 子表信息  +位置信息 

//     /// <summary>
//     ///  Local Agent  
//     /// </summary>
//     public AddJobAddressDtoOutput local_agent { get; set; }

//     /// <summary>
//     /// Overseas Agent
//     /// </summary>
//     public AddJobAddressDtoOutput overseas_agent { get; set; }


//     /// <summary>
//     /// 子表信息
//     /// </summary>
//     public List<ConShipmentDto> shipments { get; set; } = new List<ConShipmentDto>();

//     public List<RoutingDtoOutput> routing_list { get; set; } = new List<RoutingDtoOutput>();

//     public JobDocDataDtoOutput doc_data { get; set; } = new JobDocDataDtoOutput();
//     public List<CtrContainerDtoOutput> container_list { get; set; } = new List<CtrContainerDtoOutput>();
// }