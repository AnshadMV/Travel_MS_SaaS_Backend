using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.AuditDto
{
    public class WriteAuditLogDto
    {
        public Guid? TenantId { get; set; }
        public Guid UserId { get; set; }
        public string ServiceName { get; set; } = default!;
        public string EntityName { get; set; } = default!;
        public Guid EntityId { get; set; }
        public byte ActionId { get; set; }        // 1=Create 2=Update 3=Delete
        public object? Before { get; set; }       // will be serialized to JSON
        public object? After { get; set; }
    }
}
