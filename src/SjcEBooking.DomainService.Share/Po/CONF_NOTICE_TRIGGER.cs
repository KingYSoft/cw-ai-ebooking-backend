using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class CONF_NOTICE_TRIGGER : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1 = active
        /// </summary>
        public int is_active { get; set; }
        /// <summary>
        /// 1 = enable
        /// </summary>
        public int has_enable { get; set; }

        [MaxLength(200)]
        public string trigger_code { get; set; }
        [Column(TypeName = "ntext")]
        public string trigger_desc { get; set; }
        /// <summary>
        /// 触发器类型，如：booking 状态变更时
        /// </summary>
        [MaxLength(200)]
        public string trigger_type { get; set; }
        /// <summary>
        /// 状态节点，多个 逗号 隔开
        /// </summary>
        [MaxLength(200)]
        public string trigger_value { get; set; }

        /// <summary>
        /// 规则代码
        /// </summary>
        [MaxLength(200)]
        public string rule_code { get; set; }
        /// <summary>
        /// 规则内容，如 [booking status] == RCF
        /// </summary>
        [Column(TypeName = "ntext")]
        public string rule_text { get; set; }
        /// <summary>
        /// Y=YES, 默认 N
        /// </summary>
        [MaxLength(10)]
        public string is_send_message { get; set; }
        /// <summary>
        /// 分公司 ID ,多个 逗号 隔开
        /// </summary>
        [MaxLength(200)]
        public string barnch_id { get; set; }
        /// <summary>
        /// USER ID ,多个 逗号 隔开
        /// </summary>
        [MaxLength(200)]
        public string user_id { get; set; }
        [MaxLength(200)]
        public string notice_subject { get; set; }
        [MaxLength(500)]
        public string content { get; set; }
        [MaxLength(200)]
        public string jump_url { get; set; }
        public string notice_type { get; set; }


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
