using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SYS_GROUP_PERMISSION_NAME : Entity<long>, IPk
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// related sys_group_permission
        /// </summary>
        [MaxLength(36)]
        public string group_permission_pk { get; set; }

        [MaxLength(200)]
        public string permission_name { get; set; }
    }
}

