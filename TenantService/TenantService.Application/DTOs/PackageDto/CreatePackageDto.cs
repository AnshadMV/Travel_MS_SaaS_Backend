using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.DTOs.PackageDto
{
    public class CreatePackageDto
    {
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public short DurationDays { get; set; }
        public byte StatusId { get; set; } = 1;
        public List<string>? Places { get; set; }         // day-wise places
        public List<string>? Inclusions { get; set; }
        public List<string>? Exclusions { get; set; }
    }
    public class UpdatePackageDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? BasePrice { get; set; }
        public short? DurationDays { get; set; }
    }

    public class PackageListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public decimal BasePrice { get; set; }
        public short DurationDays { get; set; }
        public string Status { get; set; } = default!;
        public int Version { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class PackageDetailDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public short DurationDays { get; set; }
        public string Status { get; set; } = default!;
        public int Version { get; set; }
        public List<string> Places { get; set; } = new();
        public List<string> Inclusions { get; set; } = new();
        public List<string> Exclusions { get; set; } = new();
    }
}
