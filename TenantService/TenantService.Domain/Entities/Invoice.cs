using CoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace TenantService.Domain.Entities
{
    public class Invoice :BaseEntity
    {
        public byte ReferenceTypeId { get; set; }
        public Guid ReferenceId { get; set; }
        public string InvoiceNumber { get; set; } = default!;
        public decimal TotalAmount { get; set; }
        public byte StatusId { get; set; }
        public DateTime IssuedOn { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
