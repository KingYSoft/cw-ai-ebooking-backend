using Abp.Application.Services.Dto;
using Abp.Auditing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.WhsOrder.Dto
{
    public class WhsOrderSaveOutput : EntityDto<long>
    {
        public string pk { get; set; }
        /// <summary>
        /// order no
        /// </summary>
        public string wso_consign_no { get; set; }

    }
}
