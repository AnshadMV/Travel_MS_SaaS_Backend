using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenantService.Application.DTOs.Common;
using TenantService.Application.DTOs.PackageDto;
using TenantService.Application.Interfaces.IRepositories;
using TenantService.Application.Interfaces.IServices;

namespace TenantService.Application.Services
{
    public class PackageService(IPackageRepository repository) : IPackageService
    {
        private readonly IPackageRepository _repo = repository;

        public async Task<GeneralResponseDto<List<PackageListDto>>> GetAllAsync(Guid tenantId)
        {
            var data = await _repo.GetAllAsync(tenantId);
            return GeneralResponseDto<List<PackageListDto>>.Ok(200, "Packages fetched", data);
        }

        public async Task<GeneralResponseDto<PackageDetailDto>> GetByIdAsync(Guid tenantId, Guid id)
        {
            var data = await _repo.GetByIdAsync(tenantId, id);
            if (data == null) return GeneralResponseDto<PackageDetailDto>.Failure(404, "Package not found");
            return GeneralResponseDto<PackageDetailDto>.Ok(200, "Package fetched", data);
        }

        public async Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreatePackageDto dto, Guid createdBy)
        {
            var id = await _repo.CreateAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(201, "Package created", id.ToString());
        }

        public async Task<GeneralResponseDto<string>> UpdateAsync(Guid tenantId, Guid id, UpdatePackageDto dto, Guid modifiedBy)
        {
            await _repo.UpdateAsync(tenantId, id, dto, modifiedBy);
            return GeneralResponseDto<string>.Ok(200, "Package updated");
        }

        public async Task<GeneralResponseDto<string>> UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy)
        {
            await _repo.UpdateStatusAsync(tenantId, id, statusId, modifiedBy);
            return GeneralResponseDto<string>.Ok(200, "Package status updated");
        }

        public async Task<GeneralResponseDto<string>> DeleteAsync(Guid tenantId, Guid id, Guid deletedBy)
        {
            await _repo.SoftDeleteAsync(tenantId, id, deletedBy);
            return GeneralResponseDto<string>.Ok(200, "Package deleted");
        }
    }
}
