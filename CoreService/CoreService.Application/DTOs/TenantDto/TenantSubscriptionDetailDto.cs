using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.TenantDto
{
    public class TenantSubscriptionDetailDto
    {
        public string PlanName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime PlanEndOn { get; set; }
        public string Status { get; set; } = default!;  // from SubscriptionStatus.Name
        public bool AutoRenew { get; set; }
    }

}
