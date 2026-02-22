using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.TenantDto
{
    public class LoginCheckDto
    {
        // User fields
        public Guid UserId { get; set; }
        public Guid? TenantId { get; set; }
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public bool UserIsActive { get; set; }
        public bool IsBlocked { get; set; }

        // Tenant fields (null for platform users)
        public bool? TenantIsActive { get; set; }
        public bool? TenantIsDeleted { get; set; }

        // Subscription fields (null for platform users)
        public DateTime? SubscriptionEndDate { get; set; }
    }

}
