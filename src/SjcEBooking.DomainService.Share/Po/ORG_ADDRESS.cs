using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class ORG_ADDRESS : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// related org header pk
        /// </summary>
        [MaxLength(200)]
        public string org_header { get; set; }

        /// <summary>
        /// 1: active, 0: inactive
        /// </summary> 
        public int is_active { get; set; }
        [MaxLength(200)]
        public string code { get; set; }
        [MaxLength(200)]
        public string short_code { get; set; }
        [MaxLength(200)]
        public string company_name { get; set; }
        /// <summary>
        /// OFC,SHIPPER,CONSIGNEE,NOTIFY_PARTY
        /// </summary>
        [MaxLength(200)]
        public string address_type { get; set; }
        [MaxLength(200)]
        public string address1 { get; set; }
        [MaxLength(200)]
        public string address2 { get; set; }
        [MaxLength(200)]
        public string address3 { get; set; }
        [MaxLength(200)]
        public string city { get; set; }
        [MaxLength(200)]
        public string state { get; set; }
        [MaxLength(200)]
        public string postal_code { get; set; }
        [MaxLength(200)]
        public string country_code { get; set; }
        [MaxLength(200)]
        public string phone { get; set; }
        [MaxLength(200)]
        public string fax { get; set; }
        [MaxLength(200)]
        public string mobile { get; set; }
        [MaxLength(200)]
        public string email { get; set; }
        /// <summary>
        /// uncode
        /// </summary>
        [MaxLength(200)]
        public string port_code { get; set; }
        /// <summary>
        /// ZH-CN
        /// </summary>
        [MaxLength(200)]
        public string addr_language { get; set; }



        [MaxLength(200)]
        public string create_user { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }

        [MaxLength(200)]
        public string whs_factory_short_code { get; set; }
    }
}
