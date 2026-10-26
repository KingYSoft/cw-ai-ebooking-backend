using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    public class ATD_MAPPING_PORT_CODE : Entity<long>, IPk
    {
        [Comment("GUID PK")]
        public string pk { get; set; }

        [MaxLength(200)]
        public string port_code { get; set; }

        [MaxLength(200)]
        public string mapping_port_code { get; set; }
    }
}
