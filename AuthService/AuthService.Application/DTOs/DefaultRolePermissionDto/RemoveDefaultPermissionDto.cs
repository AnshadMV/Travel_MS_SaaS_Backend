using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.DefaultRolePermissionDto
{
    public class RemoveDefaultPermissionDto
    {
        public string RoleName { get; set; } = default!;
        public List<Guid> PermissionIds { get; set; } = new();
    }

}
