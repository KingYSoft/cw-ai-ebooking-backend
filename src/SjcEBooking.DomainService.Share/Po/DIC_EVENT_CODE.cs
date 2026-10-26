using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    ///  relate
    /// </summary>
    public class DIC_EVENT_CODE : Entity<long>, IPk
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
        public string event_code { get; set; }

        [MaxLength(500)]
        public string event_desc { get; set; }
        [Comment("sort")]
        public int sort { get; set; }
    }
}
