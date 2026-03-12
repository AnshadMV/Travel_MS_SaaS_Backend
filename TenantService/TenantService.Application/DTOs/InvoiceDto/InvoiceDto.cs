using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.DTOs.InvoiceDto
{
    public class CreateInvoiceDto
    {
        public byte ReferenceTypeId { get; set; }   // 1=Trip 2=Other
        public Guid ReferenceId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime? DueDate { get; set; }
        public List<CreateInvoiceItemDto> Items { get; set; } = new();
    }
    public class CreateInvoiceItemDto
    {
        public string Description { get; set; } = default!;
        public short Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class InvoiceListDto
    {
        public Guid Id { get; set; }
        public string InvoiceNumber { get; set; } = default!;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = default!;
        public DateTime IssuedOn { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class InvoiceDetailDto : InvoiceListDto
    {
        public List<InvoiceItemDto> Items { get; set; } = new();
    }

    public class InvoiceItemDto
    {
        public string Description { get; set; } = default!;
        public short Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
    }
}

