using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.PermissionDto
{
    public class PermissionDetailDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = default!;
        public string? Description { get; set; }
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public string? HttpMethod { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        // how many roles are using this permission
        public int AssignedRolesCount { get; set; }
    }

}
