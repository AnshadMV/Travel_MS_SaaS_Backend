using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.RolePermissionDto
{
    public class GlobalRevokeResultDto
    {
        public string PermissionCode { get; set; } = default!;
        public string RoleName { get; set; } = default!;
        public int TenantsAffected { get; set; }
        public List<string> TenantNames { get; set; } = new();
        public List<string> ProcessedCodes { get; set; } = new();
        public List<string> NotFoundCodes { get; set; } = new();
    }


}
