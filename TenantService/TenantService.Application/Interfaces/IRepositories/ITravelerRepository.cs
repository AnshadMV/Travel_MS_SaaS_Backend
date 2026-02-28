using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.Interfaces.IRepositories
{
    using TenantService.Application.DTOs.TravelerDto;
    public interface ITravelerRepository
    {
        Task<List<TravelerListDto>> GetAllAsync(Guid tenantId);
        Task<TravelerDetailDto?> GetByIdAsync(Guid tenantId, Guid id);
        Task<Guid> CreateAsync(Guid tenantId, CreateTravelerDto dto, Guid createdBy);
        Task UpdateAsync(Guid tenantId, Guid id, UpdateTravelerDto dto, Guid modifiedBy);
        Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy);
        Task AddDocumentAsync(Guid tenantId, Guid travelerId, AddTravelerDocumentDto dto, Guid createdBy);
        Task RemoveDocumentAsync(Guid tenantId, Guid documentId, Guid deletedBy);
    }
}
