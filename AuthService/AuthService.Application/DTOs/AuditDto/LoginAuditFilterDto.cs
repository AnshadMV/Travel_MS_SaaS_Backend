using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.AuditDto
{
    public class LoginAuditFilterDto
    {
        public Guid? UserId { get; set; }
        public Guid? TenantId { get; set; }
        public string? Status { get; set; }          // "Success" or "Failed"
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
