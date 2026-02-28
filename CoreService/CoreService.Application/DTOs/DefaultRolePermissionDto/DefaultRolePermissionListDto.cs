using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.DefaultRolePermissionDto
{
    public class DefaultRolePermissionListDto
    {
        public string RoleName { get; set; } = default!;
        public List<DefaultPermissionItemDto> Permissions { get; set; } = new();
    }

}
