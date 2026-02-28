using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.AuthDto
{

    public class MeResponseDto
    {
        public Guid UserId { get; set; }
        public Guid? TenantId { get; set; }

        public string? TenantName { get; set; }
        public string? Code { get; set; }
        public DateTime? LastLoginedAt { get; set; }
        public string? TenantStatus { get; set; }

        public SubscriptionDto? TenantSubscription { get; set; }

        public List<RoleWithPermissionsDto> Roles { get; set; } = new();

        public TenantVerificationDto? TenantVerification { get; set; }
    }

    public class SubscriptionDto
    {
        public string PlanName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime PlanEndOn { get; set; }
        public byte StatusId { get; set; }
    }

    public class RoleWithPermissionsDto
    {
        public string RoleName { get; set; } = default!;
        public List<string> Permissions { get; set; } = new();
    }

    public class TenantVerificationDto
    {
        public bool IsVerified { get; set; }
        public string? VerificationLevel { get; set; }
        public DateTime? VerifiedOn { get; set; }
    }

}
