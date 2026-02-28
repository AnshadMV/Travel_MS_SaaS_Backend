using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Application.DTOs.StaffDto
{
    public class StaffDetailDto : StaffListDto
    {
        public DateTime? LastLoginAt { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }

}
