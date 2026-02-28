using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.DefaultRolePermissionDto
{
    public class DefaultPermissionItemDto
    {
        public Guid Id { get; set; }        
        public Guid PermissionId { get; set; }
        public string Code { get; set; } = default!;
        public string? Description { get; set; }
        public string? ControllerName { get; set; }
        public string? HttpMethod { get; set; }
        public bool IsActive { get; set; }
    }

}
