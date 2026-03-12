using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.StaffDto
{
    public class CreateTravelerDto
    {
        [DefaultValue("traveler@gmail.com")]
        public string Email { get; set; } = default!;

        [DefaultValue("+919400300166")]
        public string? Phone { get; set; }

        [DefaultValue("Traveler@123")]
        public string Password { get; set; } = default!;
    }

}
