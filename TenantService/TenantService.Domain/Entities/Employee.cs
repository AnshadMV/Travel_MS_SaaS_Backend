using CoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; } = default!;
        public byte RoleId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public decimal? Salary { get; set; }
        public bool IsActive { get; set; }
    }
}
