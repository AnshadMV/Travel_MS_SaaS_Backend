using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.DTOs.TravelerDto
{
    public class CreateTravelerDto
    {
        public string Name { get; set; } = default!;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? PassportNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
    public class UpdateTravelerDto
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? PassportNumber { get; set; }
    }

    public class TravelerListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class TravelerDetailDto : TravelerListDto
    {
        public string? PassportNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public List<TravelerDocumentDto> Documents { get; set; } = new();
    }

    public class TravelerDocumentDto
    {
        public Guid Id { get; set; }
        public string DocumentType { get; set; } = default!;
        public string FileUrl { get; set; } = default!;
    }

    public class AddTravelerDocumentDto
    {
        public byte DocumentTypeId { get; set; }
        public string FileUrl { get; set; } = default!;
    }
}

