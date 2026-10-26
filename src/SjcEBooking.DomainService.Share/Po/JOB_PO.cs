using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class JOB_PO : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// shipment pk
        /// </summary>
        [MaxLength(200)]
        public string shipment_pk { get; set; }

        [MaxLength(200)]
        public string po_number { get; set; }
        [MaxLength(200)]
        public string item_no { get; set; }
        [MaxLength(200)]
        public string ref_no { get; set; }

        [Column(TypeName = "ntext")]
        public string desc { get; set; }
        public int? qty { get; set; }
        public int? package { get; set; }
        [MaxLength(200)]
        public string packtype { get; set; }
        [Precision(18, 5)]
        public decimal? weight { get; set; }
        [Precision(18, 5)]
        public decimal? cbm { get; set; }

        /// <summary>
        /// select po_head 
        /// </summary>
        [MaxLength(200)]
        public string po_head_pk { get; set; }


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
