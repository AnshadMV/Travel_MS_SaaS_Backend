using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IRepositories
{
    public interface IOtpRepository
    {
        Task SaveOtpAsync(Guid userId, string code, byte purposeId, DateTime expiresOn);
        Task VerifyEmailOtpAsync(Guid userId, Guid tenantId, string code);
        Task<string?> GetUserEmailAsync(Guid userId);
        Task<(Guid UserId, string Email)?> GetTenantAdminAsync(Guid tenantId);
    }
}
