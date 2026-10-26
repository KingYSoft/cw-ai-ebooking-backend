using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class SUN_TRANSACTION : CreationAuditedEntity<long>, IPk
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }


        [MaxLength(200)]
        public string sun_status { get; set; }

        [MaxLength(200)]
        public string sun_date { get; set; }

        /// <summary>
        /// AP AR
        /// </summary>
        [MaxLength(200)]
        public string sun_ledger { get; set; }
        [Precision(18, 5)]
        public decimal? sun_invoice_amount { get; set; }
        [MaxLength(200)]
        public string sun_invoice_currency { get; set; }
        [MaxLength(200)]
        public string sun_billing_party { get; set; }
        [MaxLength(200)]
        public string sun_charge_code { get; set; }
        /// <summary>
        /// branch pk
        /// </summary>
        [MaxLength(200)]
        public string sun_branch { get; set; }

        [MaxLength(200)]
        public string sun_shipment_no { get; set; }
        /// <summary>
        /// related pk
        /// </summary>
        [MaxLength(200)]
        public string sun_parent_id { get; set; }
        /// <summary>
        /// TEMP / JCH
        /// </summary>
        [MaxLength(200)]
        public string sun_parent_table { get; set; }

        [MaxLength(200)]
        public string sun_etd { get; set; }
    }
}
