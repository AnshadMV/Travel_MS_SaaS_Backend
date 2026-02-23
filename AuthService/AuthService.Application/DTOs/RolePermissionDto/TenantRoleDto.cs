using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.RolePermissionDto
{
    public class TenantRoleDto
    {
        public Guid RoleId { get; set; }
        public string RoleName { get; set; } = default!;
        public bool IsSystemRole { get; set; }
        public bool IsActive { get; set; }
        public int AssignedPermissionsCount { get; set; }
    }

}
