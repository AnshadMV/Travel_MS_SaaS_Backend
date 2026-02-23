using AuthService.Application.DTOs.AuditDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IRepositories
{
    public interface IAuditRepository
    {
        // Write
        Task WriteGlobalAuditAsync(WriteAuditLogDto dto);
        Task WriteLoginAuditAsync(WriteLoginAuditDto dto);

        // Read — GlobalAuditLogs
        Task<PagedResult<GlobalAuditLogDto>> GetGlobalAuditLogsAsync(GlobalAuditFilterDto filter);

        // Read — LoginAuditLogs
        Task<PagedResult<LoginAuditLogDto>> GetLoginAuditLogsAsync(LoginAuditFilterDto filter);
    }
}
