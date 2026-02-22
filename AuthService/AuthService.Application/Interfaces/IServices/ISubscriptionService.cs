using AuthService.Application.DTOs.GeneralDto.AuthService.Application.DTOs;
using AuthService.Application.DTOs.SubscriptionDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IServices
{
    public interface ISubscriptionService
    {
        // ── Plans
        Task<GeneralResponseDto<List<PlanListDto>>> GetAllPlansAsync();
        Task<GeneralResponseDto<string>> CreatePlanAsync(CreatePlanDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> UpdatePlanAsync(Guid planId, UpdatePlanDto dto, Guid modifiedBy);
        Task<GeneralResponseDto<string>> TogglePlanActiveAsync(Guid planId, Guid modifiedBy);
        Task<GeneralResponseDto<string>> SoftDeletePlanAsync(Guid planId, Guid deletedBy);

        // ── Tenant Subscriptions
        Task<GeneralResponseDto<List<TenantSubscriptionResponseDto>>> GetTenantsWithSubscriptionsAsync();
        Task<GeneralResponseDto<AssignSubscriptionResponseDto>> AssignSubscriptionAsync(Guid tenantId, AssignSubscriptionDto dto, Guid assignedBy);
        Task<GeneralResponseDto<string>> CancelSubscriptionAsync(Guid tenantId, Guid cancelledBy);
    }


}
