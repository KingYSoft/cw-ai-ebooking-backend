using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class ORG_CONTACT : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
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
        public string contact_name { get; set; }
        [MaxLength(200)]
        public string salutation { get; set; }
        [MaxLength(200)]
        public string language { get; set; }
        [MaxLength(200)]
        public string social_media_type { get; set; }
        [MaxLength(200)]
        public string social_media_id { get; set; }
        [MaxLength(200)]
        public string title { get; set; }
        [MaxLength(200)]
        public string gender { get; set; }
        [MaxLength(200)]
        public string job_category { get; set; }
        [MaxLength(200)]
        public string phone { get; set; }
        [MaxLength(200)]
        public string mobile { get; set; }
        [MaxLength(200)]
        public string email { get; set; }
        [MaxLength(200)]
        public string profile_photo { get; set; }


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
