using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.TenantDto
{
    public class RegisterTenantDto
    {
        [DefaultValue("Agency123")]

        public string Name { get; set; } = default!;
        [DefaultValue("AGNT_123")]

        public string Code { get; set; } = default!;
        [DefaultValue(1)]

        public byte StatusId { get; set; }
        [DefaultValue("admin@agentgmail.com")]

        public string AdminEmail { get; set; } = default!;
        [DefaultValue("admin@123")]

        public string Password { get; set; } = default!;

        public Guid PlanId { get; set; }
        [DefaultValue(1)]


        public byte IsActive { get; set; }
    }

}
