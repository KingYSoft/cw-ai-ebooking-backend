using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Domain.Entities;

namespace SjcEBooking.Application.User.Dto
{
    public class UserSwitchBranchInput
    {
        public string company_pk { get; set; }
        public string branch_pk { get; set; }
        public string dept_pk { get; set; }
    }
}
