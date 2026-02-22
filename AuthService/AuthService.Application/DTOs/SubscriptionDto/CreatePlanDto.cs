using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.SubscriptionDto
{
    public class CreatePlanDto
    {
        [DefaultValue("Enterprise")]
        public string Name { get; set; } = default!;
        [DefaultValue(2999.00)]
        public decimal PriceMonthly { get; set; }
        [DefaultValue(29999.00)]
        public decimal PriceYearly { get; set; }
        [DefaultValue(50)]
        public short MaxUsers { get; set; }
        [DefaultValue(1000)]
        public int MaxLeadsPerMonth { get; set; }
        [DefaultValue(200)]
        public int MaxPackages { get; set; }
        public string? FeaturesJson { get; set; }

        [DefaultValue(30)]
        public int DurationDays { get; set; }
    }




}
