using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Domain.Entities
{
    public class Tenant:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
        public byte StatusId { get; set; }
        public Guid? PlanId { get; set; }
        public byte IsActive { get; set; }
        public bool IsVerified { get; set; } 

        public DateTime? LastLoginAt { get; set; }


    }

}
