using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.AuditDto
{
    public class WriteLoginAuditDto
    {
        public Guid UserId { get; set; }
        public Guid? TenantId { get; set; }
        public string? IpAddress { get; set; }
        public string? DeviceInfo { get; set; }
        public string Status { get; set; } = default!;  // "Success" or "Failed"
    }
}
