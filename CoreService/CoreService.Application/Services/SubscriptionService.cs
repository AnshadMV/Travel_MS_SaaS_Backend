// ================================================================
//  SubscriptionService.cs  — FULL REPLACEMENT
//  Path: CoreService.Application/Services/
// ================================================================

namespace CoreService.Application.Services
{
    using CoreService.Application.DTOs.GeneralDto.CoreService.Application.DTOs;
    using CoreService.Application.DTOs.SubscriptionDto;
    using CoreService.Application.Interfaces.IRepositories;
    using CoreService.Application.Interfaces.IServices;

    public class SubscriptionService(ISubscriptionRepository repository, IRedisCacheService cache) : ISubscriptionService
    {
        private readonly ISubscriptionRepository _repository = repository;
        private readonly IRedisCacheService _cache = cache;   // ← add this

        // ── GET ALL PLANS ─────────────────────────────────────────
        public async Task<GeneralResponseDto<List<PlanListDto>>> GetAllPlansAsync()
        {
            var plans = await _repository.GetAllPlansAsync();
            return GeneralResponseDto<List<PlanListDto>>.Success(
                200, "Plans fetched successfully", plans);
        }

        // ── CREATE PLAN ───────────────────────────────────────────
        public async Task<GeneralResponseDto<string>> CreatePlanAsync(
            CreatePlanDto dto, Guid createdBy)
        {
            var newId = await _repository.CreatePlanAsync(dto, createdBy);
            return GeneralResponseDto<string>.Success(
                201, "Plan created successfully", newId.ToString());
        }

        // ── UPDATE PLAN (PATCH) ───────────────────────────────────
        public async Task<GeneralResponseDto<string>> UpdatePlanAsync(
            Guid planId, UpdatePlanDto dto, Guid modifiedBy)
        {
            await _repository.UpdatePlanAsync(planId, dto, modifiedBy);
            return GeneralResponseDto<string>.Success(200, "Plan updated successfully");
        }

        // ── TOGGLE PLAN ACTIVE ────────────────────────────────────
        public async Task<GeneralResponseDto<string>> TogglePlanActiveAsync(
            Guid planId, Guid modifiedBy)
        {
            await _repository.TogglePlanActiveAsync(planId, modifiedBy);
            return GeneralResponseDto<string>.Success(200, "Plan status toggled successfully");
        }

        // ── SOFT DELETE PLAN ──────────────────────────────────────
        // Uses try/catch to handle the "tenants still active" warning
        // gracefully — returns 200 with an informational message
        public async Task<GeneralResponseDto<string>> SoftDeletePlanAsync(
            Guid planId, Guid deletedBy)
        {
            try
            {
                await _repository.SoftDeletePlanAsync(planId, deletedBy);
                return GeneralResponseDto<string>.Success(200, "Plan deleted successfully");
            }
            catch (InvalidOperationException ex)
            {
                // Plan deleted but tenants still have active access until PlanEndOn
                // This is informational, not an error — still return 200
                return GeneralResponseDto<string>.Success(200, ex.Message);
            }
        }

        // ── GET TENANTS WITH SUBSCRIPTIONS ───────────────────────
        public async Task<GeneralResponseDto<List<TenantSubscriptionResponseDto>>>
            GetTenantsWithSubscriptionsAsync()
        {
            var data = await _repository.GetTenantsWithSubscriptionsAsync();
            return GeneralResponseDto<List<TenantSubscriptionResponseDto>>.Success(
                200, "Tenants with subscriptions fetched successfully", data);
        }

        // ── ASSIGN / RENEW SUBSCRIPTION ───────────────────────────
        public async Task<GeneralResponseDto<AssignSubscriptionResponseDto>> AssignSubscriptionAsync(
            Guid tenantId, AssignSubscriptionDto dto, Guid assignedBy)
        {
            var data = await _repository.AssignSubscriptionAsync(tenantId, dto, assignedBy);
            // ── Bust stale subscription cache so new plan takes effect immediately
            await _cache.RemoveAsync($"tenant:subscription:{tenantId}");
            return GeneralResponseDto<AssignSubscriptionResponseDto>.Success(
                201,
                $"Subscription assigned. Access valid until {data.PlanEndOn:yyyy-MM-dd}.",
                data);
        }

        // ── CANCEL SUBSCRIPTION ───────────────────────────────────
        public async Task<GeneralResponseDto<string>> CancelSubscriptionAsync(
            Guid tenantId, Guid cancelledBy)
        {
            await _repository.CancelSubscriptionAsync(tenantId, cancelledBy);

            // ── Bust subscription cache so SubscriptionValidationMiddleware
            //    immediately blocks this tenant on next request
            await _cache.RemoveAsync($"tenant:subscription:{tenantId}");
            return GeneralResponseDto<string>.Success(200, "Subscription cancelled successfully");
        }
    }
}