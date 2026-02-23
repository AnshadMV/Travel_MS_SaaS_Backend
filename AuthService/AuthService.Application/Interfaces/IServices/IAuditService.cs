using AuthService.Application.DTOs.AuditDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IServices
{
    public interface IAuditService
    {
        // Called internally by any service after Create/Update/Delete
        Task LogAsync(WriteAuditLogDto dto);

        // Called internally by AuthService after Login attempt
        Task LogLoginAsync(WriteLoginAuditDto dto);
    }
}
