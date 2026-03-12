using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.SubscriptionDto
{
    public class SubscriptionDetailDto
    {
        public Guid Id { get; set; }
        public string PlanName { get; set; } = default!;
        public decimal PriceMonthly { get; set; }
        public decimal PriceYearly { get; set; }
        public int DurationDays { get; set; }   // plan's default duration
        public DateTime StartDate { get; set; }
        public DateTime PlanEndOn { get; set; }   // this tenant's actual end date
        public string Status { get; set; } = default!;
        public bool AutoRenew { get; set; }
        public bool IsActive { get; set; }

        // Calculated — no DB column needed
        public int DaysRemaining =>
            Math.Max(0, (int)(PlanEndOn - DateTime.UtcNow).TotalDays);
    }


}
