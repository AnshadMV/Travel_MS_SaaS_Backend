using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.SubscriptionDto
{
    public class UpdatePlanDto
    {
        public string? Name { get; set; }
        public decimal? PriceMonthly { get; set; }
        public decimal? PriceYearly { get; set; }
        public short? MaxUsers { get; set; }
        public int? MaxLeadsPerMonth { get; set; }
        public int? MaxPackages { get; set; }
        public string? FeaturesJson { get; set; }
        public int? DurationDays { get; set; }   
    }


}
