using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SYS_GROUP_PERMISSION : Entity<long>, IPk
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// related group
        /// </summary>
        [MaxLength(36)]
        public string group_pk { get; set; }

        [MaxLength(36)]
        public string company_pk { get; set; }
        [MaxLength(36)]
        public string branch_pk { get; set; }
        [MaxLength(36)]
        public string dept_pk { get; set; }
        /// <summary>
        /// Y = allow
        /// </summary>
        public string is_allow { get; set; }
    }
}

