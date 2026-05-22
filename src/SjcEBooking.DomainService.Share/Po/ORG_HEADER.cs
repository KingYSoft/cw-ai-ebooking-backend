using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class ORG_HEADER : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// org code
        /// </summary>
        [MaxLength(200)]
        public string org_code { get; set; }

        public int org_is_active { get; set; }
        /// <summary>
        /// full company name
        /// </summary>
        [MaxLength(200)]
        public string org_full_name { get; set; }
        /// <summary>
        /// is consignee
        /// </summary>

        public int org_is_consignee { get; set; }
        /// <summary>
        /// is shipper
        /// </summary>

        public int org_is_consignor { get; set; }
        /// <summary>
        /// is transport client
        /// </summary>

        public int org_is_transport_client { get; set; }
        /// <summary>
        /// is warehouse client
        /// </summary>

        public int org_is_warehouse_client { get; set; }

        public int org_is_forwarder { get; set; }

        public int org_is_shipping_provider { get; set; }

        public int org_is_air_cto { get; set; }

        public int org_is_sea_cto { get; set; }

        public int org_is_air_line { get; set; }

        public int org_is_broker { get; set; }

        public int org_is_container_yard { get; set; }

        public int org_is_local_transport { get; set; }

        public int org_is_shipping_line { get; set; }

        public int org_is_container_leasing_company { get; set; }

        public int org_is_global_account { get; set; }

        public int org_is_national_account { get; set; }

        public int org_is_temp_account { get; set; }

        public int org_is_distribution_centre { get; set; }

        public int org_is_vgm_contractor { get; set; }
        public int org_is_payable { get; set; }
        public int org_is_receivable { get; set; }


        [MaxLength(200)]
        public string org_language { get; set; }
        [MaxLength(200)]
        public string org_category { get; set; }
        [MaxLength(200)]
        public string org_screening_status { get; set; }
        [MaxLength(200)]
        public string org_approved_by { get; set; }

        [MaxLength(200)]
        public string create_user { get; set; }
        [MaxLength(200)]
        public string last_modify_user { get; set; }
    }
}