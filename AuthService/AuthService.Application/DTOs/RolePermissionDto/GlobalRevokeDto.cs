using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.RolePermissionDto
{
    public class GlobalRevokeDto
    {
        // Which role name to target across all tenants
        // e.g. "TenantAdmin", "Guide", "Traveler"
        public string RoleName { get; set; } = default!;
        public List<string> PermissionCodes { get; set; } = new(); // ✅ multiple
    }

}
