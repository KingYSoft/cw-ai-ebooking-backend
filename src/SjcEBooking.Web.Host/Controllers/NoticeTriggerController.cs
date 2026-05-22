// using Abp.Application.Services.Dto;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Booking.Dto;
// using SjcEBooking.Application.NoticeTrigger;
// using SjcEBooking.Application.NoticeTrigger.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.PortCode;
// using SjcEBooking.Application.PortCode.Dto;
// using SjcEBooking.Application.Shipment.Dto;
// using SjcEBooking.Application.VoyageTrack;
// using SjcEBooking.Application.VoyageTrack.Dto;
// using SjcEBooking.Web.Core.Controllers;
// using System.Collections.Generic;
// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;

// namespace SjcEBooking.Web.Host.Controllers
// {
//     /// <summary>
//     /// 触发器配置表
//     /// </summary>
//     [Route("noticetrigger")]
//     public class NoticeTriggerController : SjcEBookingControllerBase
//     {
//         private readonly INoticeTriggerApplication _noticetriggerapplication;
//         private readonly IVoyageTrackApplication  _voyage;

//         public NoticeTriggerController(INoticeTriggerApplication noticetriggerapplication, IVoyageTrackApplication voyageTrackApplication)
//         {
//             _noticetriggerapplication = noticetriggerapplication;
//             _voyage = voyageTrackApplication;
//         }

//         /// <summary>
//         /// 查询列表
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("query-page")]
//         public async Task<JsonResponse<PagedResultDto<ConfNoticeTriggerDtoOutput>>> QueryPage([FromQuery]NoticeTriggerQueryInput input)
//         {
//             var data = await _noticetriggerapplication.QueryPage(input);
//             return new JsonResponse<PagedResultDto<ConfNoticeTriggerDtoOutput>>
//             {
//                 Data = data
//             };
//         }




//         /// <summary>
//         /// 创建或更新
//         /// </summary>
//         [HttpPost]
//         [Route("save")]
//         public async Task<JsonResponse<ConfNoticeTriggerDtoOutput>> Save([FromBody] ConfNoticeTriggerCreateUpdateDtoInput input)
//         {
//             var data = await _noticetriggerapplication.Save(input);
//             return new JsonResponse<ConfNoticeTriggerDtoOutput>
//             {
//                 Data = data
//             };
//         }



//         /// <summary>
//         /// 删除消息推送配置表
//         /// </summary>
//         [Route("delete/{id}")]
//         [HttpPost]
//         public async Task<JsonResponse> Delete([Required] long id)
//         {
//             await _noticetriggerapplication.Delete(id);
//             return new JsonResponse();
//         }

//         /// <summary>
//         /// 查询触发器 字典 消息类型  业务状态list
//         /// </summary>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("GetTriggerDic")]
//         public async Task<JsonResponse<NoticeTriggerDicOutput>> GetTriggerDic()
//         {
//             return new JsonResponse<NoticeTriggerDicOutput>
//             {
//                 Data = await _noticetriggerapplication.GetTriggerDic()
//             };
//         }


//         /// <summary>
//         /// 查询船轨迹信息
//         /// </summary>
//         /// <returns></returns>
//         [HttpGet]
//         [Route("Getvoyage")]
//         public async Task<JsonResponse<List<VoyageTrackListOutput>>> Getvoyage()
//         {
//             return new JsonResponse<List<VoyageTrackListOutput>>
//             {
//                 Data = await _voyage.Getvoyage()
//             };
//         } 
//     }
// }
