using AuthService.Application.DTOs.AuditDto;
using AuthService.Application.Interfaces.IRepositories;
using AuthService.Application.Interfaces.IServices;

namespace AuthService.Application.Services
{
    public class AuditService(IAuditRepository repository) : IAuditService
    {
        private readonly IAuditRepository _repository = repository;

        public async Task LogAsync(WriteAuditLogDto dto)
        {
            // Fire and forget — audit failure must never break main flow
            try
            {
                await _repository.WriteGlobalAuditAsync(dto);
            }
            catch
            {
                // Silently swallow — logging should never crash the app
            }
        }

        public async Task LogLoginAsync(WriteLoginAuditDto dto)
        {
            try
            {
                await _repository.WriteLoginAuditAsync(dto);
            }
            catch
            {
                // Silently swallow
            }
        }
    }
}