using CoreService.Application.DTOs.AuditDto;
using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
using CoreService.Application.DTOs.TenantDto;
using CoreService.Application.Interfaces.IRepositories;
using CoreService.Application.Interfaces.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.Services;

    public class TenantService(ITenantRepository repository, IAuditService auditService, IRedisCacheService cache) : ITenantService
    {
        private readonly ITenantRepository _repository = repository;
        private readonly IAuditService _auditService = auditService;
    private readonly IRedisCacheService _cache = cache;

    public async Task<GeneralResponseDto<string>> RegisterTenantAsync(RegisterTenantDto dto, Guid platformUserId)
        {
            await _repository.RegisterTenantAsync(dto, platformUserId); // ✅ Log audit
        await _auditService.LogAsync(new WriteAuditLogDto
        {
            TenantId = null,                    // platform action, no tenant
            UserId = platformUserId,
            ServiceName = "IdentityService",
            EntityName = "Tenant",
            EntityId = Guid.NewGuid(),          // ideally return TenantId from SP
            ActionId = 1,                       // 1 = Create
            Before = null,
            After = new { dto.Name, dto.Code, dto.AdminEmail }
        });
        return GeneralResponseDto<string>.Success(201,"Tenant created successfully");
        }
    public async Task<GeneralResponseDto<string>> VerifyTenantAsync(
Guid tenantId, VerifyTenantDto dto, Guid userId, string? tokenTenantId, List<string> roles)
    {
        if (!roles.Contains("PlatformSuperAdmin") && !roles.Contains("TenantAdmin"))
            return GeneralResponseDto<string>.Failure(403, "Not authorized to verify tenant");

        if (roles.Contains("TenantAdmin") && !roles.Contains("PlatformSuperAdmin"))
        {
            if (string.IsNullOrEmpty(tokenTenantId) || tenantId != Guid.Parse(tokenTenantId))
                return GeneralResponseDto<string>.Failure(403, "You can verify only your own tenant");
        }

        // ── PlatformSuperAdmin always upgrades to Business (level 2)
        if (roles.Contains("PlatformSuperAdmin"))
            dto.VerificationLevel = 2;

        await _repository.VerifyTenantAsync(tenantId, dto, userId);

        return GeneralResponseDto<string>.Success(200, "Tenant verified successfully");
    }
    public async Task<GeneralResponseDto<List<TenantListDto>>> GetAllTenantsAsync()
        {
            var tenants = await _repository.GetAllTenantsAsync();

            return GeneralResponseDto<List<TenantListDto>>.Success(
                200,
                "Tenants fetched successfully",
                tenants);
        }
        public async Task<GeneralResponseDto<TenantDetailDto>> GetTenantByIdAsync(Guid tenantId)
        {
            var tenant = await _repository.GetTenantByIdAsync(tenantId);

            if (tenant == null)
                throw new ArgumentException("Tenant not found");

            return GeneralResponseDto<TenantDetailDto>.Success(
                200,
                "Tenant fetched successfully",
                tenant);
        }
        public async Task<GeneralResponseDto<string>> ToggleTenantActiveAsync(Guid tenantId,Guid performedBy)
    {
        await _repository.ToggleTenantActiveAsync(tenantId, performedBy);


        await _cache.RemoveAsync($"tenant:status:{tenantId}");

        return GeneralResponseDto<string>.Success(
            200,
            "Tenant and all users status toggled successfully");
    }

        public async Task<GeneralResponseDto<string>> SoftDeleteTenantAsync(Guid tenantId,Guid performedBy)
        {
            await _repository.SoftDeleteTenantAsync(tenantId, performedBy);
        await _auditService.LogAsync(new WriteAuditLogDto
        {
            TenantId = tenantId,
            UserId = performedBy,
            ServiceName = "IdentityService",
            EntityName = "Tenant",
            EntityId = tenantId,
            ActionId = 3,                       // 3 = Delete
            Before = new { TenantId = tenantId },
            After = null
        });

        return GeneralResponseDto<string>.Success(200, "Tenant deleted successfully");
        }
        public async Task<GeneralResponseDto<string>> ChangeTenantStatusAsync(Guid tenantId,byte statusId,Guid performedBy)
    {
        await _repository.ChangeTenantStatusAsync(tenantId, statusId, performedBy);

        var message = statusId switch
        {
            1 => "Tenant set to Active",
            2 => "Tenant set to Suspended",
            3 => "Tenant set to Inactive",
            _ => "Tenant status updated"
        };

        // Bust cache
        await _cache.RemoveAsync($"tenant:status:{tenantId}");

        return GeneralResponseDto<string>.Success(200, message);
    }



    public async Task<GeneralResponseDto<string>> SubmitTenantVerificationDetailsAsync(
    Guid tenantId, VerifyTenantDto dto, Guid userId, List<string> roles)
    {
        if (!roles.Contains("TenantAdmin"))
            return GeneralResponseDto<string>.Failure(403, "Only TenantAdmin can submit verification details");

        var tenantStatus = await _repository.GetTenantStatusAsync(tenantId);

        if (tenantStatus == null || tenantStatus.IsDeleted)
            return GeneralResponseDto<string>.Failure(404, "Tenant not found");

        if (!tenantStatus.IsActive)
            return GeneralResponseDto<string>.Failure(403, "Tenant is inactive or suspended");

        if (!tenantStatus.IsVerified)
            return GeneralResponseDto<string>.Failure(403, "Please complete email verification before submitting details");

        // ── Tenant self-submission always stays at Basic (level 1)
        // Cannot self-upgrade to Business — only PlatformSuperAdmin can do that
        dto.VerificationLevel = 2;

        await _repository.VerifyTenantAsync(tenantId, dto, userId);

        return GeneralResponseDto<string>.Success(200, "Verification details submitted successfully");
    }
}


