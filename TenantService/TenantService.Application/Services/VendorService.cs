using TenantService.Application.DTOs.Common;
using TenantService.Application.DTOs.VendorDto;
using TenantService.Application.Interfaces.IRepositories;
using TenantService.Application.Interfaces.IServices;

namespace TenantService.Application.Services
{
    public class VendorService(IVendorRepository repository) : IVendorService
    {
        private readonly IVendorRepository _repo = repository;

        // ── VENDORS ───────────────────────────────────────────────

        public async Task<GeneralResponseDto<List<VendorListDto>>> GetAllAsync(Guid tenantId)
        {
            var data = await _repo.GetAllAsync(tenantId);
            return GeneralResponseDto<List<VendorListDto>>.Ok(
                200, "Vendors fetched successfully", data);
        }

        public async Task<GeneralResponseDto<VendorListDto>> GetByIdAsync(Guid tenantId, Guid id)
        {
            var data = await _repo.GetByIdAsync(tenantId, id);
            if (data == null)
                return GeneralResponseDto<VendorListDto>.Failure(404, "Vendor not found");
            return GeneralResponseDto<VendorListDto>.Ok(200, "Vendor fetched", data);
        }

        public async Task<GeneralResponseDto<string>> CreateAsync(
            Guid tenantId, CreateVendorDto dto, Guid createdBy)
        {
            var id = await _repo.CreateAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(201, "Vendor created successfully", id.ToString());
        }

        public async Task<GeneralResponseDto<string>> UpdateAsync(
            Guid tenantId, Guid id, UpdateVendorDto dto, Guid modifiedBy)
        {
            await _repo.UpdateAsync(tenantId, id, dto, modifiedBy);
            return GeneralResponseDto<string>.Ok(200, "Vendor updated successfully");
        }

        public async Task<GeneralResponseDto<string>> ToggleActiveAsync(
            Guid tenantId, Guid id, Guid modifiedBy)
        {
            await _repo.ToggleActiveAsync(tenantId, id, modifiedBy);
            return GeneralResponseDto<string>.Ok(200, "Vendor status toggled");
        }

        public async Task<GeneralResponseDto<string>> DeleteAsync(
            Guid tenantId, Guid id, Guid deletedBy)
        {
            await _repo.SoftDeleteAsync(tenantId, id, deletedBy);
            return GeneralResponseDto<string>.Ok(200, "Vendor deleted successfully");
        }

        // ── INVENTORY ─────────────────────────────────────────────

        public async Task<GeneralResponseDto<List<InventoryItemDto>>> GetInventoryAsync(Guid tenantId)
        {
            var data = await _repo.GetInventoryAsync(tenantId);
            return GeneralResponseDto<List<InventoryItemDto>>.Ok(
                200, "Inventory fetched successfully", data);
        }

        public async Task<GeneralResponseDto<string>> CreateInventoryItemAsync(
            Guid tenantId, CreateInventoryItemDto dto, Guid createdBy)
        {
            var id = await _repo.CreateInventoryItemAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(
                201, "Inventory item created successfully", id.ToString());
        }

        public async Task<GeneralResponseDto<string>> DeleteInventoryItemAsync(
            Guid tenantId, Guid itemId, Guid deletedBy)
        {
            await _repo.SoftDeleteInventoryItemAsync(tenantId, itemId, deletedBy);
            return GeneralResponseDto<string>.Ok(200, "Inventory item deleted successfully");
        }
    }
}

