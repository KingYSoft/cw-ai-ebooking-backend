using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class WHS_PO_LINE : CreationAuditedEntity<long>, IPk, ICreateUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// related WHS_PO pk
        /// </summary>
        [MaxLength(200)]
        public string wpl_po { get; set; }
        [MaxLength(200)]
        public string wpl_po_number { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        [MaxLength(200)]
        public string wpl_line_number { get; set; }
        [MaxLength(200)]
        public string wpl_product_code { get; set; }
        [MaxLength(200)]
        public string wpl_product_desc { get; set; }
        [MaxLength(200)]
        public string wpl_line_reference { get; set; }

        public int? wpl_exp_qty { get; set; }

        public int? wpl_qty_booked { get; set; }

        public int? wpl_qty_packed { get; set; }

        public int? wpl_ordered_qty { get; set; }
        [MaxLength(200)]
        public string wpl_qty_unit { get; set; }

        public int? wpl_inner_pack { get; set; }
        [Precision(18, 5)]
        public decimal? wpl_item_price { get; set; }
        [Precision(18, 5)]
        public decimal? wpl_line_price { get; set; }
        [MaxLength(200)]
        public string wpl_status { get; set; }
        [MaxLength(200)]
        public string wpl_sub_line_no { get; set; }
        [Precision(18, 5)]
        public decimal? wpl_volume { get; set; }
        [MaxLength(200)]
        public string wpl_volume_unit { get; set; }
        [Precision(18, 5)]
        public decimal? wpl_weight { get; set; }
        [MaxLength(200)]
        public string wpl_weight_unit { get; set; }
        [MaxLength(200)]
        public string wpl_additional_info { get; set; }
        [MaxLength(200)]
        public string wpl_special_int { get; set; }
        [MaxLength(200)]
        public string wpl_additiona_terms { get; set; }
        [MaxLength(200)]
        public string wpl_incoterm { get; set; }
        [MaxLength(200)]
        public string wpl_confirm_no { get; set; }
        [MaxLength(200)]
        public string wpl_required_ex_works { get; set; }
        [MaxLength(200)]
        public string wpl_required_in_store { get; set; }
        [MaxLength(200)]
        public string wpl_ship_start_date { get; set; }
        [MaxLength(200)]
        public string wpl_ship_end_date { get; set; }
        [Precision(18, 5)]
        public decimal? wpl_width { get; set; }
        [Precision(18, 5)]
        public decimal? wpl_height { get; set; }
        [Precision(18, 5)]
        public decimal? wpl_length { get; set; }
        [MaxLength(200)]
        public string wpl_hs_code { get; set; }
        [MaxLength(200)]
        public string wpl_priority_line { get; set; }
        [MaxLength(200)]
        public string wpl_early_date { get; set; }
        [MaxLength(200)]
        public string wpl_late_date { get; set; }



        [MaxLength(200)]
        public string create_user { get; set; }


    }
}
