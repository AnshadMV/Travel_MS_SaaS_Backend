using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.RolePermissionDto
{
    public class GlobalAssignResultDto
    {
        public string PermissionCode { get; set; } = default!;
        public string RoleName { get; set; } = default!;
        public int TenantsAssigned { get; set; }      // newly assigned
        public int TenantsSkipped { get; set; }       // already had it
        public List<string> AssignedTenantNames { get; set; } = new();
        public List<string> SkippedTenantNames { get; set; } = new();
        public List<string> ProcessedCodes { get; set; } = new();

        public List<string> NotFoundCodes { get; set; } = new();
    }

}
