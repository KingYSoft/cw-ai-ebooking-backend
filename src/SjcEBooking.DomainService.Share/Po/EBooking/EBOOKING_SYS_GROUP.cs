using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class EBOOKING_SYS_GROUP : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        [MaxLength(200)]
        public string code { get; set; }
        /// <summary>
        /// 1 = active
        /// </summary> 
        public int is_active { get; set; }

        [Column(TypeName = "ntext")]
        public string desc { get; set; }
        /// <summary>
        /// Y = admin
        /// </summary>
        [MaxLength(10)]

        public string is_admin { get; set; }


        [MaxLength(200)]
        public string create_user { get; set; }
        [MaxLength(200)]
        public string last_modify_user { get; set; }
    }
}

