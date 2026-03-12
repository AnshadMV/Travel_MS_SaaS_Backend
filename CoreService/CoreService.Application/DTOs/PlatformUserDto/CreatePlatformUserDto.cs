using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.PlatformUserDto
{
    public class CreatePlatformUserDto
    {
        [DefaultValue("support@tms.com")]
        public string Email { get; set; } = default!;

        [DefaultValue("Support@123")]
        public string Password { get; set; } = default!;

        // Must be an existing platform-level role name: PlatformSupport, MarketplaceManager etc.
        [DefaultValue("PlatformSupport")]
        public string RoleName { get; set; } = default!;
    }

}
