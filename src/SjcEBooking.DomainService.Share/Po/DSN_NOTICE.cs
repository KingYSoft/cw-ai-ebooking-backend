using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class DSN_NOTICE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1 = active
        /// </summary>
        public int is_active { get; set; }

        public long user_id { get; set; }
        [MaxLength(200)]
        public string notice_subject { get; set; }

        [MaxLength(500)]
        public string content { get; set; }
        /// <summary>
        /// Y = read, 默认 N
        /// </summary>
        [MaxLength(10)]
        public string status { get; set; }
        [MaxLength(200)]
        public string jump_url { get; set; }

        [MaxLength(200)]
        public string notice_type { get; set; }
        /// <summary>
        /// 第一次已读时间
        /// 使用 Clock.Now 赋值
        /// </summary>
        public DateTime? first_read_date { get; set; }

        /// <summary>
        /// 业务单号
        /// </summary>
        [MaxLength(200)]
        public string sys_number { get; set; }
        /// <summary>
        /// 业务 ID
        /// </summary> 
        public long sys_id { get; set; }
        /// <summary>
        /// 业务pk
        /// </summary>
        [MaxLength(200)]
        public string sys_pk { get; set; }
        /// <summary>
        /// 业务表，如：shipment => SHP
        /// </summary>
        [MaxLength(200)]
        public string sys_table { get; set; }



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
