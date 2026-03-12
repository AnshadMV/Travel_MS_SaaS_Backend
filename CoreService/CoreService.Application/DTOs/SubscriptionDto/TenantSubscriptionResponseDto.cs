using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.SubscriptionDto
{
    public class TenantSubscriptionResponseDto
    {
        public Guid TenantId { get; set; }
        public string TenantName { get; set; } = default!;
        public string TenantCode { get; set; } = default!;
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }

        public SubscriptionDetailDto? Subscription { get; set; }
    }



}
