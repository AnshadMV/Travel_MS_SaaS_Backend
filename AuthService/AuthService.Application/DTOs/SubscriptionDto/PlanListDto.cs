using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.SubscriptionDto
{
    public class PlanListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public decimal PriceMonthly { get; set; }
        public decimal PriceYearly { get; set; }
        public short MaxUsers { get; set; }
        public int MaxLeadsPerMonth { get; set; }
        public int MaxPackages { get; set; }
        public string? FeaturesJson { get; set; }
        public int DurationDays { get; set; }   
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public int ActiveTenantCount { get; set; }
    }



}
