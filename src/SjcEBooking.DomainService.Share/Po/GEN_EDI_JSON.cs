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
    public class GEN_EDI_JSON : CreationAuditedEntity<long>, IPk, ICreateUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// related table ,eg. shipment => SHP, consol => CON
        /// </summary>
        [MaxLength(200)]
        public string parent_table { get; set; }
        /// <summary>
        /// related table pk ,eg. shipment.pk, consol.pk
        /// </summary>
        [MaxLength(200)]
        public string parent_id { get; set; }
        /// <summary>
        /// 业务相关编码
        /// </summary>
        [MaxLength(200)]
        public string ref_no { get; set; }

        [MaxLength(200)]
        public string file_name { get; set; }
        /// <summary>
        /// 相对路径
        /// /edi/2026/xxxxx.json
        /// </summary>
        [MaxLength(200)]
        public string file_path { get; set; }
        /// <summary>
        /// edi no 唯一
        /// </summary>
        [MaxLength(200)]
        public string edi_number { get; set; }


        [MaxLength(200)]
        public string create_user { get; set; }
        /// <summary>
        /// 1= auto gen edi
        /// </summary>
        public int is_auto { get; set; }

        /// <summary>
        /// 勾选 docs 生成 EDI
        /// SHP / CON
        /// </summary>
        [MaxLength(200)]
        public string from_docs_edi { get; set; }

        [MaxLength(200)]
        public string processing_status_code { get; set; }

        [Column(TypeName = "ntext")]
        public string processing_log { get; set; }
    }
}