using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class PDF_RENDER_TASK : CreationAuditedEntity<long>, IPk
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(36)]
        public string business_pk { get; set; }
        /// <summary>
        /// eg. BKG, SHP, INV
        /// </summary>
        [MaxLength(200)]
        public string business_table { get; set; }

        /// <summary>
        /// the template code when the task is created, e.g. PDF_BKG_000001
        /// </summary>
        [MaxLength(200)]
        public string template_code { get; set; }
        [MaxLength(36)]
        public string template_pk { get; set; }
        [MaxLength(36)]
        public string template_version_pk { get; set; }

        [Column(TypeName = "ntext")]
        public string request_json { get; set; }
        [MaxLength(200)]
        public string output_file_name { get; set; }
        [MaxLength(200)]
        public string output_relative_path { get; set; }

        /// <summary>
        /// SUCCESS, FAILED, PENDING
        /// </summary>
        [MaxLength(200)]
        public string status { get; set; }
        [Column(TypeName = "ntext")]
        public string error_message { get; set; }
        public int? render_milliseconds { get; set; }
    }
}
