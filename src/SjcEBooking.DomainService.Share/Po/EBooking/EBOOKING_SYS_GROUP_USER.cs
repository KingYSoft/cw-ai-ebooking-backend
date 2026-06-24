using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class EBOOKING_SYS_GROUP_USER : Entity<long>, IPk
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// related user
        /// </summary>
        [MaxLength(36)]
        public string user_pk { get; set; }

        /// <summary>
        /// related group
        /// </summary>
        [MaxLength(36)]
        public string group_pk { get; set; }
    }
}

