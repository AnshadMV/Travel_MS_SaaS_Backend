using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.AuditDto
{
    public class GlobalAuditFilterDto
    {
        public Guid? TenantId { get; set; }
        public Guid? UserId { get; set; }
        public string? EntityName { get; set; }
        public string? ActionName { get; set; }   // Create / Update / Delete
        public string? ServiceName { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
