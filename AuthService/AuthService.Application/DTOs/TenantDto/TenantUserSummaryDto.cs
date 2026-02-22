using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.TenantDto
{
    public class TenantUserSummaryDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = default!;
        public bool IsActive { get; set; }
        public string RoleName { get; set; } = default!;
        public List<string> Permissions { get; set; } = new();
    }

}
