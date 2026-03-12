using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.Interfaces.IRepositories
{
    using TenantService.Application.DTOs.PackageDto;
    public interface IPackageRepository
    {
        Task<List<PackageListDto>> GetAllAsync(Guid tenantId);
        Task<PackageDetailDto?> GetByIdAsync(Guid tenantId, Guid id);
        Task<Guid> CreateAsync(Guid tenantId, CreatePackageDto dto, Guid createdBy);
        Task UpdateAsync(Guid tenantId, Guid id, UpdatePackageDto dto, Guid modifiedBy);
        Task UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy);
        Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy);
    }
}

