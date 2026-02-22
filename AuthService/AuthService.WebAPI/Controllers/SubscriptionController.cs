// ================================================================
//  SubscriptionController.cs  — FULL REPLACEMENT
//  Path: AuthService.WebAPI/Controllers/
// ================================================================

namespace AuthService.WebAPI.Controllers
{
    using AuthService.Application.DTOs.SubscriptionDto;
    using AuthService.Application.Interfaces.IServices;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/platform")]
    [Authorize]
    public class SubscriptionController(ISubscriptionService subscriptionService) : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService = subscriptionService;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

        // ── GET /api/platform/plans ───────────────────────────────
        // Roles: PlatformSuperAdmin, PlatformSupport, MarketplaceManager
        [HttpGet("plans")]
        public async Task<IActionResult> GetAllPlans()
        {
            var result = await _subscriptionService.GetAllPlansAsync();
            return StatusCode(result.StatusCode, result);
        }

        // ── POST /api/platform/plans ──────────────────────────────
        // Roles: PlatformSuperAdmin
        [HttpPost("plans")]
        public async Task<IActionResult> CreatePlan([FromBody] CreatePlanDto dto)
        {
            var result = await _subscriptionService.CreatePlanAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── PATCH /api/platform/plans/{planId} ────────────────────
        // Changed from PUT to PATCH — partial update, send only fields to change
        // Roles: PlatformSuperAdmin
        [HttpPatch("plans/{planId:guid}")]
        public async Task<IActionResult> UpdatePlan(
            Guid planId,
            [FromBody] UpdatePlanDto dto)
        {
            var result = await _subscriptionService.UpdatePlanAsync(planId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── PUT /api/platform/plans/{planId}/toggle-status ────────
        // When plan goes inactive: existing tenants keep access until
        // their PlanEndOn. New tenants cannot be assigned this plan.
        // Roles: PlatformSuperAdmin
        [HttpPut("plans/{planId:guid}/toggle-status")]
        public async Task<IActionResult> TogglePlanStatus(Guid planId)
        {
            var result = await _subscriptionService.TogglePlanActiveAsync(planId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── DELETE /api/platform/plans/{planId} ───────────────────
        // Soft delete. Tenants keep access until their PlanEndOn.
        // Response message tells how many tenants are still active.
        // Roles: PlatformSuperAdmin
        [HttpDelete("plans/{planId:guid}")]
        public async Task<IActionResult> DeletePlan(Guid planId)
        {
            var result = await _subscriptionService.SoftDeletePlanAsync(planId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── GET /api/platform/subscriptions/tenants ───────────────
        // All tenants with their active subscription details
        // Roles: PlatformSuperAdmin, PlatformSupport
        [HttpGet("subscriptions/tenants")]
        public async Task<IActionResult> GetTenantsWithSubscriptions()
        {
            var result = await _subscriptionService.GetTenantsWithSubscriptionsAsync();
            return StatusCode(result.StatusCode, result);
        }

        // ── POST /api/platform/tenants/{tenantId}/subscription ────
        // Assign or renew subscription.
        // Send PlanEndOn = exact date when access should end:
        //   Trial    → DateTime.UtcNow.AddDays(30)
        //   Monthly  → DateTime.UtcNow.AddMonths(1)
        //   Yearly   → DateTime.UtcNow.AddYears(1)
        //   Custom   → any future date
        // Roles: PlatformSuperAdmin
        [HttpPost("tenants/{tenantId:guid}/subscription")]
        public async Task<IActionResult> AssignSubscription(
            Guid tenantId,
            [FromBody] AssignSubscriptionDto dto)
        {
            var result = await _subscriptionService.AssignSubscriptionAsync(
                tenantId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        // ── PUT /api/platform/tenants/{tenantId}/subscription/cancel
        // Roles: PlatformSuperAdmin
        [HttpPut("tenants/{tenantId:guid}/subscription/cancel")]
        public async Task<IActionResult> CancelSubscription(Guid tenantId)
        {
            var result = await _subscriptionService.CancelSubscriptionAsync(
                tenantId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }
    }
}