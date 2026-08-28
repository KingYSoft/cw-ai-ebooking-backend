using Abp.Application.Services.Dto;
using Sjc.Application.WhsWarehouse.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sjc.Application.WhsWarehouse
{
    public interface IWhsWarehouseApplication
    {
        /// <summary>
        /// Warehouse 分页列表
        /// 只返回当前用户部门关联的 Warehouse
        /// </summary>
        Task<PagedResultDto<WhsWarehouseOutput>> PageWhsWarehouse(WhsWarehouseQueryInput input);
        /// <summary>
        /// 根据 PK 查询 Warehouse 详情
        /// 当前用户只能查询自己部门关联的 Warehouse
        /// </summary>
        Task<WhsWarehouseOutput> GetWhsWarehouseByPk(WhsWarehousePkInput input);
        /// <summary>
        /// Warehouse 新增/修改
        /// pk 为空表示新增，pk 有值表示修改
        /// Warehouse 自动关联当前登录用户的部门
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<WhsWarehouseOutput> SaveWhsWarehouse(WhsWarehouseSaveInput input);
        /// <summary>
        /// 删除 Warehouse
        /// 如果还关联其他部门，只解除当前部门关系；
        /// 如果没有其他部门关联，同时删除 Warehouse 主表。
        /// </summary>
        Task DeleteWhsWarehouse(WhsWarehousePkInput input);

        /// <summary>
        /// 查询当前用户部门可选择的 Warehouse 下拉列表
        /// </summary>
        Task<List<WhsWarehouseSelectOutput>> QueryWhsWarehouseSelect(WhsWarehouseSelectQueryInput input);
    }
}
