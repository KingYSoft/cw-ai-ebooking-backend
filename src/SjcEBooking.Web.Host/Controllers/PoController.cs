// using System.ComponentModel.DataAnnotations;
// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;
// using Facade.Core.Web;
// using Microsoft.AspNetCore.Mvc;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.PoManagement;
// using SjcEBooking.Application.PoManagement.Dto;
// using SjcEBooking.Web.Core.Controllers;

// namespace SjcEBooking.Web.Host.Controllers;

// /// <summary>
// /// PO管理API控制器
// /// </summary>
// [Route("api/po")]
// public class PoController : SjcEBookingControllerBase
// {
//     private readonly IPoManagementApplication _poManagementApplication;

//     public PoController(IPoManagementApplication poManagementApplication)
//     {
//         _poManagementApplication = poManagementApplication;
//     }

//     /// <summary>
//     /// 搜索PO列表（分页）
//     /// </summary>
//     /// <returns></returns>
//     [HttpPost]
//     [Route("search")]
//     public async Task<JsonResponse<PagedResultDto<PoHeadDtoOutput>>> Search([FromBody] PoSearchInput input)
//     {
//         var result = await _poManagementApplication.SearchPoList(input);
//         return new JsonResponse<PagedResultDto<PoHeadDtoOutput>>(result);
//     }

//     /// <summary>
//     /// 根据ID获取PO详情（包括明细行）
//     /// </summary>
//     /// <param name="id">PO主表ID</param>
//     /// <returns></returns>
//     [HttpGet]
//     [Route("get")]
//     public async Task<JsonResponse<PoDetailOutput>> Get([Required] string id)
//     {
//         var result = await _poManagementApplication.GetPoDetail(id);
//         return new JsonResponse<PoDetailOutput>(result);
//     }

//     /// <summary>
//     /// 保存PO（新增或更新）
//     /// </summary>
//     /// <param name="input">PO数据</param>
//     /// <returns></returns>
//     [HttpPost]
//     [Route("save")]
//     public async Task<JsonResponse<PoSaveOutput>> Save([FromBody] PoSaveInput input)
//     {
//         var result = await _poManagementApplication.SavePo(input);
//         return new JsonResponse<PoSaveOutput>(result);
//     }

//     /// <summary>
//     /// 删除PO
//     /// </summary>
//     /// <param name="input">包含ID的请求</param>
//     /// <returns></returns>
//     [HttpPost]
//     [Route("delete")]
//     public async Task<JsonResponse<bool>> Delete([FromBody] IdInput<long> input)
//     {
//         await _poManagementApplication.DeletePo(input.id);
//         return new JsonResponse<bool>(true);
//     }

//     /// <summary>
//     /// 上传PO文件（预留接口，暂未实现）
//     /// </summary>
//     /// <returns></returns>
//     [HttpPost]
//     [Route("upload")]
//     public async Task<JsonResponse<PoUploadOutput>> Upload()
//     {
//         var result = await _poManagementApplication.UploadPo(new PoUploadInput());
//         return new JsonResponse<PoUploadOutput>(result);
//     }
// }

// /// <summary>
// /// ID输入通用类
// /// </summary>
// /// <typeparam name="T"></typeparam>
// public class IdInput<T>
// {
//     /// <summary>
//     /// ID
//     /// </summary>
//     public T id { get; set; }
// }
