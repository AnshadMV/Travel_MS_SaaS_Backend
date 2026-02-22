using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.SubscriptionDto
{
    public class AssignSubscriptionResponseDto
    {
        public Guid TenantId { get; set; }
        public Guid PlanId { get; set; }
        public string PlanName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime PlanEndOn { get; set; }     
        public int DurationDays { get; set; }
        public bool AutoRenew { get; set; }
        public bool IsActive { get; set; }
    }

}
