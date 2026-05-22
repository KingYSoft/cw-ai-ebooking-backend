
using Abp.AutoMapper;
using SjcEBooking.Application.Po.Dto;
using SjcEBooking.DomainService.Share.Po;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Logs.Dto
{
    [AutoMapFrom(typeof(AUDIT_LOG))]
    public class QueryAuditLogOutpuDto : AuditLogDtoOutput
    {
    }
}