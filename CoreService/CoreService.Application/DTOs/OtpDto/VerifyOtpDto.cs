using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.OtpDto;

    public class VerifyOtpDto
    {
        public string Otp { get; set; } = default!;
    }
