using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Domain.Entities
{
    //namespace CoreService.Domain.Entities;
    public class RefreshTokens : BaseEntity
    {
        public Guid UserId { get; set; }
        public string Token { get; set; } = default!;
        public DateTime ExpiresOn { get; set; }
        public DateTime? RevokedOn { get; set; }
        public string? DeviceInfo { get; set; }
        public string? IpAddress { get; set; }
        
    }


}
