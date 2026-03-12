using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.PlatformUserDto
{
    public class UpdatePlatformUserDto
    {
        [DefaultValue("+919400300000")]
        public string? Phone { get; set; }
    }

}
