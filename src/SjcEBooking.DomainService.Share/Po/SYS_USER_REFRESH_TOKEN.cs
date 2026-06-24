using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SYS_USER_REFRESH_TOKEN : Entity<long>
    {
        public long user_id { get; set; }
        public int tenant_id { get; set; }

        // 只保存 refresh token 的 hash，避免数据库泄露明文 token。
        [DisableAuditing]
        [MaxLength(200)]
        public string token_hash { get; set; }

        // 绑定 access token 的 jti，刷新时用于校验 token 是否配套。
        [MaxLength(64)]
        public string jwt_id { get; set; }

        public DateTime expires_time { get; set; }

        // 有值表示 token 已撤销，刷新和登出都会写入。
        public DateTime? revoked_time { get; set; }

        // refresh token 轮换后记录新 token 的 hash，方便后续审计追踪。
        [DisableAuditing]
        [MaxLength(200)]
        public string replaced_by_token_hash { get; set; }

        public DateTime created_time { get; set; }

        [MaxLength(64)]
        public string created_ip { get; set; }

        [MaxLength(64)]
        public string revoked_ip { get; set; }

        public byte[] row_version { get; set; }
    }
}
