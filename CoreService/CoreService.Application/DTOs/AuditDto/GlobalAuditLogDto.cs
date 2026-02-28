using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.AuditDto
{
    public class GlobalAuditLogDto
    {
        public Guid Id { get; set; }
        public Guid? TenantId { get; set; }
        public string? TenantName { get; set; }
        public Guid UserId { get; set; }
        public string UserEmail { get; set; } = default!;
        public string ServiceName { get; set; } = default!;
        public string EntityName { get; set; } = default!;
        public Guid EntityId { get; set; }
        public string ActionName { get; set; } = default!;  // Create/Update/Delete
        public string? BeforeJson { get; set; }
        public string? AfterJson { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
