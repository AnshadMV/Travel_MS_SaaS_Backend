using CoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Domain.Entities
{
    public class Vendor  :BaseEntity
    {
        public string Name { get; set; } = default!;
        public byte VendorTypeId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public decimal? Rating { get; set; }
        public bool IsActive { get; set; }
    }
}
