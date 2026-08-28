// using SjcEBooking.Application.Po.Dto;
// using SjcEBooking.Application.Routing.Dto;
// using Abp.Application.Services.Dto;
// using System.Threading.Tasks;

// namespace SjcEBooking.Application.Routing
// {
//     /// <summary>
//     /// Routing 应用服务接口
//     /// </summary>
//     public interface IRoutingApplication : ISjcEBookingApplicationBase
//     {
//         /// <summary>
//         /// 分页查询 Routing 列表（根据 parent_pk 过滤）
//         /// </summary>
//         Task<PagedResultDto<RoutingDtoOutput>> QueryPage(RoutingQueryInput input);

//         /// <summary>
//         /// 根据主键获取 Routing 详情
//         /// </summary>
//         Task<RoutingDtoOutput> GetById(long id);

//         /// <summary>
//         /// 根据业务主键获取 Routing
//         /// </summary>
//         Task<RoutingDtoOutput> GetByPk(string pk);

//         /// <summary>
//         /// 创建 Routing
//         /// </summary>
//         Task<RoutingDtoOutput> Create(RoutingCreateInput input);

//         /// <summary>
//         /// 更新 Routing
//         /// </summary>
//         Task<RoutingDtoOutput> Update(RoutingUpdateInput input);

//         /// <summary>
//         /// 删除 Routing（根据系统 ID）
//         /// </summary>
//         Task Delete(long id);

//         /// <summary>
//         /// 根据业务主键删除 Routing
//         /// </summary>
//         Task DeleteByPk(string pk);
//         Task Save(RoutingSaveInput input);

//     }
// }
