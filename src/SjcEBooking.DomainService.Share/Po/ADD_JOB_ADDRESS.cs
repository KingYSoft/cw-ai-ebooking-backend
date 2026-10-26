using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class ADD_JOB_ADDRESS : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1=active, 0=inactive
        /// </summary>
        public int add_is_active { get; set; }

        /// <summary>
        /// table pk
        /// </summary>
        [MaxLength(200)]
        public string add_parent_id { get; set; }
        /// <summary>
        /// table code, e.g. SHP
        /// </summary>
        [MaxLength(200)]
        public string add_parent_table_code { get; set; }


        /// <summary>
        /// address pk
        /// </summary>
        [MaxLength(200)]
        public string add_address { get; set; }
        /// <summary>
        /// SHIPPER,CONSIGNEE,NOTIFY_PARTY
        /// </summary>
        [MaxLength(200)]
        public string add_address_type { get; set; }

        [MaxLength(200)]
        public string add_address_code { get; set; }
        [MaxLength(200)]
        public string add_address_short_code { get; set; }
        [MaxLength(200)]
        public string add_address_name { get; set; }
        [MaxLength(200)]
        public string add_contact { get; set; }
        [MaxLength(200)]
        public string add_address_override { get; set; }
        [MaxLength(200)]
        public string add_address1 { get; set; }
        [MaxLength(200)]
        public string add_address2 { get; set; }
        [MaxLength(200)]
        public string add_address3 { get; set; }
        [MaxLength(200)]
        public string add_city { get; set; }
        [MaxLength(200)]
        public string add_postal_code { get; set; }
        [MaxLength(200)]
        public string add_state { get; set; }
        [MaxLength(200)]
        public string add_country_code { get; set; }
        [MaxLength(200)]
        public string add_phone { get; set; }
        [MaxLength(200)]
        public string add_mobile { get; set; }
        [MaxLength(200)]
        public string add_fax { get; set; }
        [MaxLength(200)]
        public string add_email { get; set; }
        [MaxLength(200)]
        public string add_gov_reg_num { get; set; }
        [MaxLength(200)]
        public string add_port_code { get; set; }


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
