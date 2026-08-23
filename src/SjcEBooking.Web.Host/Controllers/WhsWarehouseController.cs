using Abp.Application.Services.Dto;
using Facade.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sjc.Application.WhsWarehouse;
using Sjc.Application.WhsWarehouse.Dto;
using SjcEBooking.Web.Core.Controllers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sjc.Web.Host.Controllers
{
    [Route("whs-warehouse")]
    public class WhsWarehouseController : SjcEBookingControllerBase
    {
        private readonly IWhsWarehouseApplication _whsWarehouseApplication;

        public WhsWarehouseController(
            IWhsWarehouseApplication whsWarehouseApplication)
        {
            _whsWarehouseApplication = whsWarehouseApplication;
        }

        /// <summary>
        /// Warehouse 分页列表
        /// 只返回当前登录用户部门关联的 Warehouse
        /// </summary>
        /// <param name="input">分页和过滤条件</param>
        /// <returns></returns>
        [HttpPost("page")]
        [NoToken]
        public async Task<PagedResultDto<WhsWarehouseOutput>> PageWhsWarehouse([FromBody] WhsWarehouseQueryInput input)
        {
            return await _whsWarehouseApplication.PageWhsWarehouse(input);
        }

        /// <summary>
        /// 根据 Warehouse PK 查询详情
        /// 当前用户只能查询自己部门关联的 Warehouse
        /// </summary>
        /// <param name="pk">Warehouse PK</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<WhsWarehouseOutput> GetWhsWarehouseByPk(string pk)
        {
            var input = new WhsWarehousePkInput
            {
                pk = pk
            };

            return await _whsWarehouseApplication
                .GetWhsWarehouseByPk(input);
        }

        /// <summary>
        /// Warehouse 新增/修改
        /// pk 为空表示新增，pk 有值表示修改
        /// Warehouse 自动关联当前登录用户部门
        /// </summary>
        /// <param name="input">Warehouse 保存数据</param>
        /// <returns></returns>
        [HttpPost("save")]
        [NoToken]
        public async Task<WhsWarehouseOutput> SaveWhsWarehouse([FromBody] WhsWarehouseSaveInput input)
        {
            return await _whsWarehouseApplication.SaveWhsWarehouse(input);
        }

        /// <summary>
        /// 删除 Warehouse
        /// 如果 Warehouse 还关联其他部门，只解除当前部门关系；
        /// 如果没有其他部门关联，同时删除 Warehouse 主表。
        /// </summary>
        /// <param name="pk">Warehouse PK</param>
        /// <returns></returns>
        [HttpDelete]
        public async Task DeleteWhsWarehouse(string pk)
        {
            var input = new WhsWarehousePkInput
            {
                pk = pk
            };

            await _whsWarehouseApplication.DeleteWhsWarehouse(input);
        }

        /// <summary>
        /// Warehouse 下拉列表
        /// 只返回当前登录用户部门关联的 Warehouse。
        /// 支持 warehouse_code、warehouse_name、short_name 模糊查询。
        /// </summary>
        [HttpPost("select")]
        public async Task<List<WhsWarehouseSelectOutput>> QueryWhsWarehouseSelect([FromBody] WhsWarehouseSelectQueryInput input)
        {
            return await _whsWarehouseApplication.QueryWhsWarehouseSelect(input);
        }
    }
}