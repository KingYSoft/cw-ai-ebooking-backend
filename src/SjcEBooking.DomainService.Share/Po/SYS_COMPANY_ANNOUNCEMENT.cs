
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SYS_COMPANY_ANNOUNCEMENT : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        [MaxLength(500)]
        public string an_title { get; set; }
        /// <summary>
        /// 公告内容
        /// </summary>
        [Column(TypeName = "ntext")]
        public string an_content { get; set; }
        /// <summary>
        /// 公告类型：1-系统公告，2-重要通知，3-活动公告，4-维护通知
        /// </summary>
        public int an_type { get; set; }
        /// <summary>
        /// 优先级：1-普通，2-中等，3-重要，4-紧急
        /// </summary>
        public int an_priority { get; set; }
        /// <summary>
        /// 0-草稿，1-已发布，2-已下线，3-已删除
        /// </summary>
        public int an_status { get; set; }
        /// <summary>
        /// 目标用户：0-全部用户，1-仅登录用户，2-仅VIP用户，3-指定用户
        /// </summary>
        [MaxLength(500)]
        public string an_target_audience { get; set; }
        /// <summary>
        /// 指定用户的ID列表，JSON格式，当target_audience=3时使用
        /// </summary>
        [MaxLength(500)]
        public string an_target_user_ids { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime? an_publish_time { get; set; }
        /// <summary>
        /// 过期时间，NULL表示永不过期
        /// </summary>
        public DateTime? an_expire_time { get; set; }

        /// <summary>
        /// 浏览次数
        /// </summary>
        public int an_view_count { get; set; }
        /// <summary>
        /// 1 = top
        /// </summary>
        public int an_is_top { get; set; }
        /// <summary>
        /// 附件URL列表，JSON格式
        /// </summary>
        [Column(TypeName = "ntext")]
        public string an_attachment_urls { get; set; }
        /// <summary>
        /// 摘要
        /// </summary>
        [MaxLength(500)]
        public string an_summary { get; set; }
        /// <summary>
        /// 封面图片URL
        /// </summary>
        [MaxLength(500)]
        public string an_cover_image { get; set; }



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
