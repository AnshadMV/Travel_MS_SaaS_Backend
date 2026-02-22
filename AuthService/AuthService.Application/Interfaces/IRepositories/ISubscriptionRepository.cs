using AuthService.Application.DTOs.SubscriptionDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IRepositories
{
    public interface ISubscriptionRepository
    {
        // ── Plans
        Task<List<PlanListDto>> GetAllPlansAsync();
        Task<Guid> CreatePlanAsync(CreatePlanDto dto, Guid createdBy);
        Task UpdatePlanAsync(Guid planId, UpdatePlanDto dto, Guid modifiedBy);
        Task TogglePlanActiveAsync(Guid planId, Guid modifiedBy);
        Task SoftDeletePlanAsync(Guid planId, Guid deletedBy);

        // ── Tenant Subscriptions
        Task<List<TenantSubscriptionResponseDto>> GetTenantsWithSubscriptionsAsync();
        Task<AssignSubscriptionResponseDto> AssignSubscriptionAsync(Guid tenantId, AssignSubscriptionDto dto, Guid assignedBy);
        Task CancelSubscriptionAsync(Guid tenantId, Guid cancelledBy);
   
    }


}
