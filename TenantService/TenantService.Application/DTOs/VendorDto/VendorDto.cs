using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.DTOs.VendorDto
{
    public class CreateVendorDto
    {
        public string Name { get; set; } = default!;
        public byte VendorTypeId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
    public class UpdateVendorDto
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public decimal? Rating { get; set; }
    }

    public class VendorListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string VendorType { get; set; } = default!;
        public string? Phone { get; set; }
        public decimal? Rating { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateInventoryItemDto
    {
        public Guid VendorId { get; set; }
        public string Name { get; set; } = default!;
        public byte InventoryTypeId { get; set; }
        public short Capacity { get; set; }
        public decimal BasePrice { get; set; }
    }

    public class InventoryItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string InventoryType { get; set; } = default!;
        public string VendorName { get; set; } = default!;
        public short Capacity { get; set; }
        public decimal BasePrice { get; set; }
        public bool IsActive { get; set; }
    }
}
