using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.RolePermissionDto
{
    public class RolePermissionsDto
    {
        public Guid RoleId { get; set; }
        public string RoleName { get; set; } = default!;
        public string TenantName { get; set; } = default!;
        public List<PermissionItemDto> AssignedPermissions { get; set; } = new();
        public List<PermissionItemDto> AvailablePermissions { get; set; } = new();
    }


}
