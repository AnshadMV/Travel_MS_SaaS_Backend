using TenantService.Application.DTOs.Common;
using TenantService.Application.DTOs.TravelerDto;
using TenantService.Application.Interfaces.IRepositories;
using TenantService.Application.Interfaces.IServices;

namespace TenantService.Application.Services
{
    public class TravelerService(ITravelerRepository repository) : ITravelerService
    {
        private readonly ITravelerRepository _repo = repository;

        // ── TRAVELERS ─────────────────────────────────────────────

        public async Task<GeneralResponseDto<List<TravelerListDto>>> GetAllAsync(Guid tenantId)
        {
            var data = await _repo.GetAllAsync(tenantId);
            return GeneralResponseDto<List<TravelerListDto>>.Ok(
                200, "Travelers fetched successfully", data);
        }

        public async Task<GeneralResponseDto<TravelerDetailDto>> GetByIdAsync(
            Guid tenantId, Guid id)
        {
            var data = await _repo.GetByIdAsync(tenantId, id);
            if (data == null)
                return GeneralResponseDto<TravelerDetailDto>.Failure(404, "Traveler not found");
            return GeneralResponseDto<TravelerDetailDto>.Ok(200, "Traveler fetched", data);
        }

        public async Task<GeneralResponseDto<string>> CreateAsync(
            Guid tenantId, CreateTravelerDto dto, Guid createdBy)
        {
            var id = await _repo.CreateAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(
                201, "Traveler created successfully", id.ToString());
        }

        public async Task<GeneralResponseDto<string>> UpdateAsync(
            Guid tenantId, Guid id, UpdateTravelerDto dto, Guid modifiedBy)
        {
            await _repo.UpdateAsync(tenantId, id, dto, modifiedBy);
            return GeneralResponseDto<string>.Ok(200, "Traveler updated successfully");
        }

        public async Task<GeneralResponseDto<string>> DeleteAsync(
            Guid tenantId, Guid id, Guid deletedBy)
        {
            await _repo.SoftDeleteAsync(tenantId, id, deletedBy);
            return GeneralResponseDto<string>.Ok(200, "Traveler deleted successfully");
        }

        // ── DOCUMENTS ─────────────────────────────────────────────

        public async Task<GeneralResponseDto<string>> AddDocumentAsync(
            Guid tenantId, Guid travelerId,
            AddTravelerDocumentDto dto, Guid createdBy)
        {
            await _repo.AddDocumentAsync(tenantId, travelerId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(200, "Document added successfully");
        }

        public async Task<GeneralResponseDto<string>> RemoveDocumentAsync(
            Guid tenantId, Guid documentId, Guid deletedBy)
        {
            await _repo.RemoveDocumentAsync(tenantId, documentId, deletedBy);
            return GeneralResponseDto<string>.Ok(200, "Document removed successfully");
        }
    }
}

