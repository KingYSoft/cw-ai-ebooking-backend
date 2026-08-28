using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SYS_USER : SYS_USER_BASE
    {

    }
    public abstract class SYS_USER_BASE : AuditedEntity<long>, IPk
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1 = active
        /// </summary>
        public int is_active { get; set; }
        /// <summary>
        /// 1 = can login
        /// </summary>
        public int can_login { get; set; }
        /// <summary>
        ///  1= admin
        /// </summary>
        public int is_admin { get; set; }

        [MaxLength(200)]
        public string short_code { get; set; }

        [MaxLength(200)]
        public string ui_language { get; set; }

        [MaxLength(200)]
        public string login_name { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string password_hash { get; set; }

        [MaxLength(200)]
        public string full_name { get; set; }

        [MaxLength(200)]
        public string gender { get; set; }

        [MaxLength(200)]
        public string title { get; set; }

        [MaxLength(200)]
        public string work_phone { get; set; }

        [MaxLength(200)]
        public string work_extension { get; set; }

        [MaxLength(200)]
        public string mobile_phone { get; set; }

        [MaxLength(200)]
        public string email_address { get; set; }

        [MaxLength(200)]
        public string employment_date { get; set; }

        [MaxLength(200)]
        public string departure_date { get; set; }

        [MaxLength(200)]
        public string user_signature { get; set; }

        [MaxLength(200)]
        public string profile_photo { get; set; }

        [MaxLength(200)]
        public string broker_id { get; set; }

        public DateTime? last_password_change_date { get; set; }

        /// <summary>
        /// 1 = never expire
        /// </summary>
        public int password_never_expire { get; set; }

        /// <summary>
        /// next review date
        /// </summary>
        public DateTime? next_review_date { get; set; }

        [MaxLength(200)]
        public string country_code { get; set; }
        /// <summary>
        /// 固定所在分公司
        /// </summary>

        [MaxLength(200)]
        public string home_branch { get; set; }
        /// <summary>
        /// 固定所在分公司部门
        /// </summary>

        [MaxLength(200)]
        public string home_department { get; set; }
        /// <summary>
        /// 最后登入的分公司
        /// </summary>

        [MaxLength(200)]
        public string last_logon_branch { get; set; }
        /// <summary>
        /// 最后登入的分公司
        /// </summary>

        [MaxLength(200)]
        public string last_logon_department { get; set; }

        [MaxLength(200)]
        public string last_logon_date { get; set; }

        public int is_robot { get; set; }

        public int is_sales_rep { get; set; }

        [MaxLength(200)]
        public string commission_basis { get; set; }

        public int is_two_factor_authentication_enabled { get; set; }

        /// <summary>
        /// 百望数电账号，用于电子开发票
        /// </summary>
        [Comment("百望数电账号，用于电子开发票")]
        [MaxLength(200)]
        public string baiwang_digital_account { get; set; }

    }
}
