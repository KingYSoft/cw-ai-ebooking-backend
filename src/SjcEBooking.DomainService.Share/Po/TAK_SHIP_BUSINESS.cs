
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class TAK_SHIP_BUSINESS : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(200)]
        public string vessel_name { get; set; }
        [MaxLength(200)]
        public string mmsi { get; set; }
        [MaxLength(200)]
        public string imo { get; set; }
        [MaxLength(200)]
        public string flag_name { get; set; }
        [MaxLength(200)]
        public string flag_name_cn { get; set; }
        [MaxLength(200)]
        public string vessel_owner { get; set; }
        [MaxLength(200)]
        public string type { get; set; }
        [MaxLength(200)]
        public string vessel_builder { get; set; }
        [MaxLength(200)]
        public string new_crawl_date { get; set; }
        [MaxLength(200)]
        public string track_status { get; set; }
        [MaxLength(200)]
        public string etd { get; set; }
        [MaxLength(200)]
        public string eta { get; set; }
        [MaxLength(200)]
        public string start_code { get; set; }
        [MaxLength(200)]
        public string end_code { get; set; }
        [MaxLength(200)]
        public string voyage { get; set; }
        [MaxLength(200)]
        public string consol_number { get; set; }
        [MaxLength(200)]
        public string mbl_number { get; set; }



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
        /// 纬度
        /// </summary>
        [MaxLength(200)]
        public string latitude { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        [MaxLength(200)]
        public string longitude { get; set; }
    }
}
