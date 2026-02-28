using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.TenantDto
{
    public class TenantListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
        public string Status { get; set; } = default!;
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? CreatedByEmail { get; set; }       // who created it
        public DateTime? LastLoginAt { get; set; }

        public TenantSubscriptionSummaryDto? Subscription { get; set; }
        public TenantVerificationSummaryDto? Verification { get; set; }
        public List<TenantUserSummaryDto> Users { get; set; } = new();
    }



}
