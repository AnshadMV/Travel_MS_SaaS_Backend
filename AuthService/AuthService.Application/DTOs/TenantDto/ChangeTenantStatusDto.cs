using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.TenantDto
{
    public class ChangeTenantStatusDto
    {
        // 1 = Active, 2 = Suspended, 3 = Inactive
        public byte StatusId { get; set; }
    }

}
