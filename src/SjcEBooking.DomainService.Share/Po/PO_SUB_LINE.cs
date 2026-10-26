using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class PO_SUB_LINE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {

        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        [MaxLength(36)]
        public string po_head_pk { get; set; }
        [MaxLength(36)]
        public string po_line_pk { get; set; }


        [MaxLength(200)]
        public string po_number { get; set; }
        [MaxLength(200)]
        public string unit_price { get; set; }
        [MaxLength(200)]
        public string bulk_qual { get; set; }
        [MaxLength(200)]
        public string style_number { get; set; }
        [MaxLength(200)]
        public string hs_code { get; set; }
        [MaxLength(200)]
        public string quota_cate { get; set; }
        /// <summary>
        /// seq
        /// </summary>
        [Comment("seq")]
        public int seq_number { get; set; }
        [MaxLength(200)]
        public string relation_code { get; set; }
        public int? qty { get; set; }
        [MaxLength(200)]
        public string uom { get; set; }
        [MaxLength(200)]
        public string product_qual { get; set; }
        [MaxLength(200)]
        public string size_code { get; set; }

        [MaxLength(200)]
        public string dest_type { get; set; }
        [MaxLength(200)]
        public string char_code { get; set; }
        [MaxLength(200)]
        public string size_desc { get; set; }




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
