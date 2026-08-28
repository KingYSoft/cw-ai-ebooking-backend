using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class JOB_APPROVE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// table pk
        /// 业务主表
        /// </summary>
        [MaxLength(200)]
        public string parent_pk { get; set; }
        /// <summary>
        /// table code eg. SHP
        /// SHP = shipment, BKG = booking, INV = invoice, etc.
        /// </summary>
        [MaxLength(200)]
        public string parent_table_code { get; set; }

        /// <summary>
        /// INV_SHP 对应 shipmnet tth
        /// INV_CON 对应 consol tth
        /// </summary>
        [MaxLength(200)]
        public string parent_type { get; set; }

        /// <summary>
        /// 1 = active, 0 = inactive
        /// </summary>
        [Comment("1 = active, 0 = inactive")]
        public int is_active { get; set; }

        /// <summary>
        /// related to branch pk
        /// </summary>
        [MaxLength(200)]
        public string branch_pk { get; set; }
        [MaxLength(200)]
        public string department_pk { get; set; }
        [MaxLength(200)]
        public string company_pk { get; set; }

        /// <summary>
        /// approve no, format can be defined by business, eg. RQ00000001
        /// var sequence = await _appSqlServerRepository.ExecuteScalarAsync<long>("SELECT NEXT VALUE FOR seq_approve");
        /// var code = $"RQ{sequence:D8}";  // RQ00000001
        /// </summary>
        [MaxLength(200)]
        public string request_unique_no { get; set; }

        /// <summary>
        /// 申请人 user id
        /// </summary>
        public long request_user_id { get; set; }
        /// <summary>
        /// short code
        /// </summary>
        [MaxLength(200)]
        public string request_user { get; set; }
        /// <summary>
        /// Clock.Now
        /// </summary>
        public DateTime? request_date { get; set; }
        /// <summary>
        /// 审批人 user id
        /// </summary>
        public long? approve_user_id { get; set; }
        /// <summary>
        /// short code
        /// </summary>
        [MaxLength(200)]
        public string approve_user { get; set; }

        /// <summary>
        /// Clock.Now
        /// </summary>
        public DateTime? approve_date { get; set; }

        /// <summary>
        /// PENDING, APPROVE, REJECT
        /// </summary>
        [MaxLength(50)]
        public string approve_status { get; set; }

        /// <summary>
        /// if approve_status == APPROVE, then this is the approve remark
        /// if approve_status == REJECT, then this is the reject reason
        /// </summary>
        [Column(TypeName = "ntext")]
        public string approve_remark { get; set; }

        /// <summary>
        /// 1 = reopen, 2 = voidInvoice, 3 = exchangeRate
        /// 22 = voidInvoiceFinance
        /// </summary>
        [Comment("1 = reopen, 2 = voidInvoice, 3 = exchangeRate")]
        public int approve_type { get; set; }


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
