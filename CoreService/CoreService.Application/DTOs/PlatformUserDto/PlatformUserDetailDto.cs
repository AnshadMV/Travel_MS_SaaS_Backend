using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.PlatformUserDto
{
    public class PlatformUserDetailDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = default!;
        public string? Phone { get; set; }
        public string RoleName { get; set; } = default!;
        public bool IsActive { get; set; }
        public bool IsBlocked { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }

}
