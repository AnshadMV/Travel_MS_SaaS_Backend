using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.DefaultRolePermissionDto
{
    public class AddDefaultPermissionDto
    {
        public string RoleName { get; set; } = default!;       // "TenantAdmin" / "Guide" / "Traveler"
        public List<Guid> PermissionIds { get; set; } = new(); // which permissions to add
    }

}
