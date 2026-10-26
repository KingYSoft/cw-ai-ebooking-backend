

using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Domain.Entities.Auditing;

namespace SjcEBooking.DomainService.Share.Po
{
    public class T_BACKGROUND_JOB_INFO : CreationAuditedEntity<long>
    {
        /// <summary>
        /// 执行环境
        /// </summary>
        [MaxLength(200)]
        public string exec_env { get; set; }

        [DefaultValue(0)]
        public int is_abandoned { get; set; }

        [MaxLength(1500)]
        public string job_args { get; set; }
        [MaxLength(1500)]
        public string job_type { get; set; }
        [DefaultValue(null)]
        public DateTime? last_try_time { get; set; }
        public DateTime next_try_time { get; set; }
        /// <summary>
        ///     Low.
        /// Low = 5,
        ///
        ///     Below normal.
        /// BelowNormal = 10,
        ///
        ///     Normal (default).
        /// Normal = 15,
        ///
        ///     Above normal.
        /// AboveNormal = 20,
        ///
        ///     High.
        /// High = 25
        /// </summary>
        [DefaultValue(15)]
        public int priority { get; set; }
        [DefaultValue(0)]
        public int try_count { get; set; }
    }
}
