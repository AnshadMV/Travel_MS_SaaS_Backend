using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.TenantDto
{
    public class RegisterTenantDto
    {
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;

        public byte StatusId { get; set; }
        public string AdminEmail { get; set; } = default!;
        public string Password { get; set; } = default!;
        public Guid PlanId { get; set; }


        public byte IsActive { get; set; }
    }

}
