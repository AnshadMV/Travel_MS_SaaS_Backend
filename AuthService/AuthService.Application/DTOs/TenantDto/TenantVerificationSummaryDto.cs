using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.TenantDto
{
    public class TenantVerificationSummaryDto
    {
        public bool IsVerified { get; set; }
        public string? VerificationLevel { get; set; }
        public DateTime? VerifiedOn { get; set; }
        public string? VerifiedByEmail { get; set; }
    }

}
