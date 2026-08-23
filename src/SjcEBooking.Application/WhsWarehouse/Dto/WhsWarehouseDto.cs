using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using SjcEBooking.Application.Common.Dto;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sjc.Application.WhsWarehouse.Dto
{
    /// <summary>
    /// Warehouse 分页查询入参
    /// </summary>
    public class WhsWarehouseQueryInput : PagedResultRequestDto
    {
        public List<QueryFilterDto> filters { get; set; } = new List<QueryFilterDto>();
    }

    /// <summary>
    /// Warehouse 新增/修改入参
    /// pk 为空表示新增，pk 有值表示修改
    /// </summary>
    [AutoMapTo(typeof(WHS_WAREHOUSE))]
    public class WhsWarehouseSaveInput : WhsWarehouseCreateUpdateDtoInput
    {
    }

    /// <summary>
    /// Warehouse 主键入参
    /// </summary>
    public class WhsWarehousePkInput
    {
        [Required]
        [MaxLength(36)]
        public string pk { get; set; }
    }

    /// <summary>
    /// Warehouse 返回对象
    /// </summary>
    [AutoMapFrom(typeof(WHS_WAREHOUSE))]
    public class WhsWarehouseOutput : WhsWarehouseDtoOutput
    {
        public string dept_pk { get; set; }
    }

    #region 下拉
    /// <summary>
    /// Warehouse 下拉查询条件
    /// </summary>
    public class WhsWarehouseSelectQueryInput
    {
        /// <summary>
        /// 查询过滤条件
        /// 支持：
        /// warehouse_code
        /// warehouse_name
        /// short_name
        /// </summary>
        public List<QueryFilterDto> filters { get; set; } = new List<QueryFilterDto>();

        /// <summary>
        /// 最大返回数量
        /// 默认 50 条
        /// </summary>
        public int MaxResultCount { get; set; } = 50;
    }

    /// <summary>
    /// Warehouse 下拉选项
    /// </summary>
    public class WhsWarehouseSelectOutput
    {
        /// <summary>
        /// Warehouse PK
        /// 前端作为下拉框 value
        /// </summary>
        public string pk { get; set; }

        /// <summary>
        /// Warehouse Code
        /// </summary>
        public string warehouse_code { get; set; }

        /// <summary>
        /// Warehouse Name
        /// </summary>
        public string warehouse_name { get; set; }

        /// <summary>
        /// Warehouse Short Name
        /// </summary>
        public string short_name { get; set; }

        /// <summary>
        /// 前端下拉框显示文本
        /// 例如：WH001 - Shanghai Warehouse
        /// </summary>
        public string label { get; set; }
    }
    #endregion
}
