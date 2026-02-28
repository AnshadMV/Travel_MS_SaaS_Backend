using CoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Domain.Entities
{
    public class Package : BaseEntity
    {
        
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public short DurationDays { get; set; }
        public byte StatusId { get; set; }
        public int Version { get; set; }
       
    }
}
