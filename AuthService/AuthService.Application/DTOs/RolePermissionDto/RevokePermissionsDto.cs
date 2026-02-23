using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.RolePermissionDto
{
    public class RevokePermissionsDto
    {
        // List of PermissionIds to revoke
        public List<Guid> PermissionIds { get; set; } = new();
    }

}
