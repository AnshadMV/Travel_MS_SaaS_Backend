
namespace CoreService.Application.DTOs.CacheDto
{
    public class TenantCacheDto
    {
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
        public DateTime CachedAt { get; set; }
    }

    public class SubscriptionCacheDto
    {
        public DateTime PlanEndOn { get; set; }
        public bool IsActive { get; set; }
        public DateTime CachedAt { get; set; }
    }
}