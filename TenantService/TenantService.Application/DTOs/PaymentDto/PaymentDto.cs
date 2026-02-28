using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.DTOs.PaymentDto
{
    public class CreatePaymentDto
    {
        public Guid InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public byte PaymentMethodId { get; set; }
        public string? TransactionRef { get; set; }
    }
    public class PaymentListDto
    {
        public Guid Id { get; set; }
        public string InvoiceNumber { get; set; } = default!;
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = default!;
        public string Status { get; set; } = default!;
        public DateTime PaidOn { get; set; }
        public string? TransactionRef { get; set; }
    }

    public class CreateVendorPaymentDto
    {
        public Guid VendorId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public byte StatusId { get; set; }
    }

    public class VendorPaymentDto
    {
        public Guid Id { get; set; }
        public string VendorName { get; set; } = default!;
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; } = default!;
    }
}
