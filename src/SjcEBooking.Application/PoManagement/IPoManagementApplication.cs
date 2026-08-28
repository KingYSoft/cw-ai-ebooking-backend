// using System.Threading.Tasks;
// using Abp.Application.Services.Dto;
// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.PoManagement.Dto;

// namespace SjcEBooking.Application.PoManagement
// {
//     /// <summary>
//     /// Po管理业务接口
//     /// </summary>
//     public interface IPoManagementApplication : ISjcEBookingApplicationBase
//     {
//         /// <summary>
//         /// 根据订单号获取PO主表详情
//         /// </summary>
//         /// <param name="number">订单号</param>
//         /// <returns>PO主表详情</returns>
//         Task<PoHeadDtoOutput> GetByPoNumber(string number);


//         /// <summary>
//         /// 分页查询商品行
//         /// </summary>
//         /// <param name="input"></param>
//         /// <returns></returns>
//         Task<PagedResultDto<PoLineDtoOutput>> PagePoLine(PoLinePageQueryInput input);

//         /// <summary>
//         /// 查询商品行详情（包含子行列表）
//         /// </summary>
//         /// <param name="poLinePk">商品行主键</param>
//         /// <returns>商品行详情（含子行）</returns>
//         Task<PoLineDetailOutput> GetPoLineDetail(string poLinePk);

//         /// <summary>
//         /// 搜索PO列表（分页）
//         /// </summary>
//         /// <param name="input">查询条件</param>
//         /// <returns>PO列表分页结果</returns>
//         Task<PagedResultDto<PoHeadDtoOutput>> SearchPoList(PoSearchInput input);

//         /// <summary>
//         /// 根据ID获取PO详情（包括明细行）
//         /// </summary>
//         /// <param name="id">PO主表ID</param>
//         /// <returns>PO详情</returns>
//         Task<PoDetailOutput> GetPoDetail(string id);

//         /// <summary>
//         /// 保存PO（新增或更新）
//         /// </summary>
//         /// <param name="input">PO数据</param>
//         /// <returns>保存结果</returns>
//         Task<PoSaveOutput> SavePo(PoSaveInput input);

//         /// <summary>
//         /// 删除PO
//         /// </summary>
//         /// <param name="id">PO主表ID</param>
//         /// <returns>删除结果</returns>
//         Task DeletePo(long id);

//         /// <summary>
//         /// 上传PO文件
//         /// </summary>
//         /// <param name="input">上传文件数据</param>
//         /// <returns>上传结果</returns>
//         Task<PoUploadOutput> UploadPo(PoUploadInput input);
//     }
// }
