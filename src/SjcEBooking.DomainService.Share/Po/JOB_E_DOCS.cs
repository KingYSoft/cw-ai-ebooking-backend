using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class JOB_E_DOCS : E_DOCS_BASE
    {

    }
    public abstract class E_DOCS_BASE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]

        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// related table ,eg. shipment => SHP
        /// </summary>

        [MaxLength(200)]
        public string parent_table { get; set; }
        /// <summary>
        /// related table pk ,eg. shipment.pk
        /// </summary>

        [MaxLength(200)]
        public string related_key { get; set; }
        [MaxLength(200)]
        public string file_name { get; set; }
        [MaxLength(200)]
        public string file_type { get; set; }
        [MaxLength(200)]
        public string file_path { get; set; }
        [MaxLength(200)]
        public string ref_no { get; set; }
        [MaxLength(1000)]
        public string remarks { get; set; }
        public DateTime? received_time { get; set; }

        [MaxLength(200)]
        public string company_pk { get; set; }
        [MaxLength(200)]
        public string department_pk { get; set; }
        [MaxLength(200)]
        public string branch_pk { get; set; }



        [MaxLength(200)]
        public string create_user { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }
        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }
        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }

        /// <summary>
        /// 1 = ebooking visible
        /// </summary>
        [Comment("1 = ebooking visible")]
        public int is_ebooking_visible { get; set; }
        [MaxLength(200)]
        public string file_type_code { get; set; }
        [MaxLength(200)]
        public string file_type_name { get; set; }

        /// <summary>
        /// warehouse order pk
        /// </summary>
        [Comment("warehouse order pk")]
        [MaxLength(200)]
        public string warehouse_pk { get; set; }

        /// <summary>
        /// 0 = FC, 1 = ebooking
        /// </summary>
        public int is_forward { get; set; }
        /// <summary>
        /// ttl_template_lines pk / con_template_lines pk
        /// </summary>
        [MaxLength(200)]
        public string ttl_pk { get; set; }
        /// <summary>
        /// AP / AR 
        /// </summary>
        [MaxLength(200)]
        public string ttl_line_type { get; set; }
        /// <summary>
        /// invoice number
        /// AR = ttl_invoice number
        /// AP = ttl_consolidated_invoice_ref 
        /// </summary>
        [MaxLength(200)]
        public string ttl_invoice_number { get; set; }
        /// <summary>
        /// SHP / CON / NON-SHP / NON-SHP-FIN / PERIODIC
        /// </summary>
        [MaxLength(200)]
        public string ttl_invoice_type { get; set; }

        /// <summary>
        /// 1 = gen edi
        /// </summary>
        public int is_gen_edi { get; set; }
        /// <summary>
        /// 生成 edi 的时间
        /// </summary>
        public DateTime? gen_edi_time { get; set; }

        /// <summary>
        /// 1 = published
        /// </summary>
        public int is_published { get; set; }
        /// <summary>
        /// published_by user name
        /// </summary>
        [MaxLength(200)]
        public string published_by { get; set; }
        public DateTime? published_time { get; set; }

        [Precision(3, 1)]
        public decimal? version_no { get; set; }
    }
}
