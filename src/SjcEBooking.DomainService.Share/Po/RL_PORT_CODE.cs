using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class RL_PORT_CODE : Entity<long>, IPk
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }
        /// <summary>
        /// 1=active, 0=inactive
        /// </summary>
        public int rl_is_active { get; set; }

        [MaxLength(10)]
        public string rl_code { get; set; }

        [MaxLength(200)]
        public string rl_port_name { get; set; }
        [MaxLength(20)]
        public string rl_iata { get; set; }

        /// <summary>
        /// 1=airport
        /// </summary>
        public int rl_has_airport { get; set; }

        /// <summary>
        /// 1=seaport
        /// </summary>
        public int rl_has_seaport { get; set; }

        /// <summary>
        /// 1=rail
        /// </summary>
        public int rl_has_rail { get; set; }
        /// <summary>
        /// 1=terminal
        /// </summary>
        public int rl_has_terminal { get; set; }

        [MaxLength(10)]
        public string rl_country_code { get; set; }

    }
}

