using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenantService.Application.DTOs.Common;
using TenantService.Application.DTOs.PackageDto;

namespace TenantService.Application.Interfaces.IServices
{
    public interface IPackageService
    {
        Task<GeneralResponseDto<List<PackageListDto>>> GetAllAsync(Guid tenantId);
        Task<GeneralResponseDto<PackageDetailDto>> GetByIdAsync(Guid tenantId, Guid id);
        Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreatePackageDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> UpdateAsync(Guid tenantId, Guid id, UpdatePackageDto dto, Guid modifiedBy);
        Task<GeneralResponseDto<string>> UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy);
        Task<GeneralResponseDto<string>> DeleteAsync(Guid tenantId, Guid id, Guid deletedBy);
    }

}
