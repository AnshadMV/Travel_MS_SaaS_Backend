using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.SubscriptionDto
{
    public class AssignSubscriptionDto
    {
        public Guid PlanId { get; set; }

        // Optional override — if NOT provided, system auto-calculates:
        //   PlanEndOn = today + Plan.DurationDays
        //
        // If PROVIDED — admin overrides the default duration:
        //   e.g. give this specific tenant 2 years on a 1-year plan
        //
        // Must be a future date if provided.

        [DefaultValue(true)]
        public bool AutoRenew { get; set; } = true;
    }



}
