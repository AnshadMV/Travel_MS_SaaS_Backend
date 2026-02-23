using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.AuditDto
{
    public class LoginAuditLogDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Email { get; set; } = default!;
        public Guid? TenantId { get; set; }
        public string? TenantName { get; set; }
        public string? IpAddress { get; set; }
        public string? DeviceInfo { get; set; }
        public string Status { get; set; } = default!;  // Success / Failed
        public DateTime CreatedOn { get; set; }
    }


}
