using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class PDF_TEMPLATE_VERSION : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// related template pk
        /// </summary>
        [MaxLength(36)]
        [Comment("related template pk")]
        public string template_pk { get; set; }
        [MaxLength(200)]
        public string version_no { get; set; }

        public int sort_no { get; set; }
        /// <summary>
        /// the path of the template file.
        /// e.g. src/Sjc.Web.Host/PdfTemplates/Booking/PDF_BKG_000001/v1/Template.cshtml
        /// </summary>
        [MaxLength(200)]
        [Comment("the path of the template file")]
        public string template_path { get; set; }
        /// <summary>
        /// Y = Published 
        /// </summary>
        [MaxLength(10)]
        [Comment("Y = published ")]
        public string is_published { get; set; }
        public DateTime? published_time { get; set; }

        [MaxLength(1000)]
        public string remark { get; set; }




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
