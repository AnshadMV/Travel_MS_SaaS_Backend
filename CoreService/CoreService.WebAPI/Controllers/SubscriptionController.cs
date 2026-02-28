namespace CoreService.WebAPI.Controllers
{
    using CoreService.Application.DTOs.SubscriptionDto;
    using CoreService.Application.Interfaces.IServices;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/platform/")]
    [Authorize]
    public class SubscriptionController(ISubscriptionService subscriptionService) : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService = subscriptionService;

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirst("userId")!.Value);

        [HttpGet("plans/getAll")]
        public async Task<IActionResult> GetAllPlans()
        {
            var result = await _subscriptionService.GetAllPlansAsync();
            return StatusCode(result.StatusCode, result);
        }
       [HttpPost("plans/create")]
        public async Task<IActionResult> CreatePlan([FromBody] CreatePlanDto dto)
        {
            var result = await _subscriptionService.CreatePlanAsync(dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

      [HttpPatch("plans/{planId:guid}/update")]
        public async Task<IActionResult> UpdatePlan(
            Guid planId,
            [FromBody] UpdatePlanDto dto)
        {
            var result = await _subscriptionService.UpdatePlanAsync(planId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("plans/{planId:guid}/toggle-status")]
        public async Task<IActionResult> TogglePlanStatus(Guid planId)
        {
            var result = await _subscriptionService.TogglePlanActiveAsync(planId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("plans/{planId:guid}/delete")]
        public async Task<IActionResult> DeletePlan(Guid planId)
        {
            var result = await _subscriptionService.SoftDeletePlanAsync(planId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("tenants/getBySubscriptions")]
        public async Task<IActionResult> GetTenantsWithSubscriptions()
        {
            var result = await _subscriptionService.GetTenantsWithSubscriptionsAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("tenants/{tenantId:guid}/subscription/assign")]
        public async Task<IActionResult> AssignSubscription(
            Guid tenantId,
            [FromBody] AssignSubscriptionDto dto)
        {
            var result = await _subscriptionService.AssignSubscriptionAsync(
                tenantId, dto, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("tenants/{tenantId:guid}/subscription/cancel")]
        public async Task<IActionResult> CancelSubscription(Guid tenantId)
        {
            var result = await _subscriptionService.CancelSubscriptionAsync(
                tenantId, CurrentUserId);
            return StatusCode(result.StatusCode, result);
        }
    }
}