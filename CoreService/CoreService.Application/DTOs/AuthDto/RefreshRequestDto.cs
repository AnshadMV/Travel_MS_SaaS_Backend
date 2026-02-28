using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.AuthDto
{
    public class RefreshRequestDto
    {
        public string RefreshToken { get; set; } = default!;
    }

}
