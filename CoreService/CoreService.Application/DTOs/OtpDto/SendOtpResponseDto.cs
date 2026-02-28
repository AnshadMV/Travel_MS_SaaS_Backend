using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.OtpDto
{
    public class SendOtpResponseDto
    {
        public string Email { get; set; } = default!;   // masked: ad***@gmail.com
        public DateTime ExpiresOn { get; set; }
    }
}
