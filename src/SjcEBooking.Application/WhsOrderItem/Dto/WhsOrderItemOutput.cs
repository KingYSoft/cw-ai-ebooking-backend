using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrderItem.Dto
{
    public class WhsOrderItemOutput : EntityDto<long>
    {
        /// <summary>
        /// GUID PK
        /// </summary>
        public string pk { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_parent_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_parent_table { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_buyer { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_seller { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_po_number { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_item { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_desc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_market { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_plant_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_packlist_no { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal? woi_gross_wt { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_gw_unit { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal? woi_net_wt { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_nw_unit { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal? woi_volume { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_vol_unit { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? woi_outer_pack { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? woi_inner_pack { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_outpack_unit { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_innerpack_unit { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? woi_pieces { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int woi_is_palletization { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int woi_is_battery_included { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int woi_is_dg { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_dg_type { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string woi_dg_desc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string create_user { get; set; }
    }
}
