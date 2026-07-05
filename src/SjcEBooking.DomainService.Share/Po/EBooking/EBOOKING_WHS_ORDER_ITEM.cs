using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class EBOOKING_WHS_ORDER_ITEM : CreationAuditedEntity<long>, IPk, ICreateUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// related pk
        /// </summary>
        [MaxLength(200)]
        public string woi_parent_id { get; set; }
        /// <summary>
        /// eg. WSO
        /// </summary>
        [MaxLength(200)]
        public string woi_parent_table { get; set; }


        [MaxLength(200)]
        public string woi_buyer { get; set; }
        [MaxLength(200)]
        public string woi_seller { get; set; }
        [MaxLength(200)]
        public string woi_po_number { get; set; }
        [MaxLength(200)]
        public string woi_item { get; set; }

        [Column(TypeName = "ntext")]
        public string woi_desc { get; set; }
        /// <summary>
        /// market pk
        /// </summary>
        [MaxLength(200)]
        public string woi_market_pk { get; set; }
        /// <summary>
        /// market code
        /// </summary>
        [MaxLength(200)]
        public string woi_market { get; set; }
        [MaxLength(200)]
        public string woi_plant_id { get; set; }
        [MaxLength(200)]
        public string woi_packlist_no { get; set; }
        [Precision(18, 5)]
        public decimal? woi_gross_wt { get; set; }
        [MaxLength(200)]
        public string woi_gw_unit { get; set; }
        [Precision(18, 5)]
        public decimal? woi_net_wt { get; set; }
        [MaxLength(200)]
        public string woi_nw_unit { get; set; }
        [Precision(18, 5)]
        public decimal? woi_volume { get; set; }
        [MaxLength(200)]
        public string woi_vol_unit { get; set; }

        public int? woi_outer_pack { get; set; }

        public int? woi_inner_pack { get; set; }
        [MaxLength(200)]
        public string woi_outpack_unit { get; set; }
        [MaxLength(200)]
        public string woi_innerpack_unit { get; set; }

        public int? woi_pieces { get; set; }
        /// <summary>
        /// 是否 托盘
        /// </summary>
        public int woi_is_palletization { get; set; }
        /// <summary>
        /// 是否包含电池
        /// </summary> 
        public int woi_is_battery_included { get; set; }
        /// <summary>
        /// 是否 危险品
        /// </summary> 
        public int woi_is_dg { get; set; }
        /// <summary>
        /// 危险品类型
        /// </summary>
        [MaxLength(200)]
        public string woi_dg_type { get; set; }
        /// <summary>
        /// 危险品说明
        /// </summary>
        [MaxLength(200)]
        public string woi_dg_desc { get; set; }



        [MaxLength(200)]
        public string create_user { get; set; }


        [MaxLength(200)]
        public string woi_invoice_no { get; set; }

        /// <summary>
        /// 关联 当前用户登入的 org_Header_pk, 用于数据隔离
        /// </summary>
        [MaxLength(200)]
        public string woi_org_header_pk { get; set; }

    }
}