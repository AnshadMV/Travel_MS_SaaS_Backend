using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.PermissionDto
{
    public class CreatePermissionDto
    {
        public string Code { get; set; } = default!;           // e.g. STAFF_GUIDE_CREATE
        public string? Description { get; set; }
        public string? ControllerName { get; set; }            // e.g. TenantStaff
        public string? ActionName { get; set; }                // e.g. CreateGuide
        public string? HttpMethod { get; set; }                // GET POST PUT PATCH DELETE
    }

}
