using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class PO_LINE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// po head pk
        /// </summary>
        [Comment("po head pk")]
        [MaxLength(36)]
        public string po_head_pk { get; set; } // 所属 head

        public int is_active { get; set; } // BIT NOT NULL DEFAULT 1

        [MaxLength(200)]
        public string po_number { get; set; } // NVARCHAR(50), -- 冗余订单号

        [Comment("line number")]
        public int line_number { get; set; } // INT NOT NULL, -- 行号
        [MaxLength(200)]
        public string product_code { get; set; }
        [MaxLength(200)]
        public string product_desc { get; set; }
        [MaxLength(200)]
        public string line_reference { get; set; }
        [MaxLength(200)]
        public string hs_code { get; set; }
        [Precision(18, 5)]
        public decimal? ordered_qty { get; set; }
        [Precision(18, 5)]
        public decimal? expected_qty { get; set; }
        [Precision(18, 5)]
        public decimal? booked_qty { get; set; }
        [Precision(18, 5)]
        public decimal? packed_qty { get; set; }
        [MaxLength(200)]
        public string qty_unit { get; set; }

        public int? inner_pack { get; set; }
        [Precision(18, 5)]
        public decimal? item_price { get; set; }

        [Precision(18, 5)]
        public decimal? line_price { get; set; }
        [Precision(18, 5)]
        public decimal? weight { get; set; }
        [MaxLength(200)]
        public string weight_unit { get; set; }
        [Precision(18, 5)]
        public decimal? volume { get; set; }
        [MaxLength(200)]
        public string volume_unit { get; set; }
        [Precision(18, 5)]
        public decimal? width { get; set; }
        [Precision(18, 5)]
        public decimal? height { get; set; }
        [Precision(18, 5)]
        public decimal? length { get; set; }
        [MaxLength(200)]
        public string required_exworks_date { get; set; }
        [MaxLength(200)]
        public string required_instore_date { get; set; }
        [MaxLength(200)]
        public string ship_start_date { get; set; }
        [MaxLength(200)]
        public string ship_end_date { get; set; }
        [MaxLength(200)]
        public string early_date { get; set; }
        [MaxLength(200)]
        public string late_date { get; set; }
        [MaxLength(200)]
        public string line_status { get; set; } // DEFAULT 'open',
        [MaxLength(200)]
        public string sub_line_no { get; set; }
        public int is_priority_line { get; set; } //BIT DEFAULT 0,
        [MaxLength(1000)]
        public string additional_info { get; set; } // NVARCHAR(1000),
        [MaxLength(500)]
        public string special_instruction { get; set; } //NVARCHAR(500),
        [MaxLength(500)]
        public string additional_terms { get; set; } //NVARCHAR(500),
        [MaxLength(200)]
        public string incoterm { get; set; }

        [MaxLength(200)]
        public string confirm_no { get; set; }




        [MaxLength(200)]
        public string create_user { get; set; }
        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }
    }
}
