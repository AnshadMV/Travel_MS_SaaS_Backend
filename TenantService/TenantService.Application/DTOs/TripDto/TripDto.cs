using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.DTOs.TripDto
{
    public class CreateTripDto
    {
        public Guid PackageId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
    public class TripListDto
    {
        public Guid Id { get; set; }
        public string PackageName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = default!;
        public int TravelerCount { get; set; }
    }

    public class TripDetailDto : TripListDto
    {
        public List<TripTravelerDto> Travelers { get; set; } = new();
        public List<TripEmployeeDto> Employees { get; set; } = new();
        public List<TripAssignmentDto> Assignments { get; set; } = new();
        public List<TripTimelineDto> Timeline { get; set; } = new();
    }

    public class TripTravelerDto
    {
        public Guid TravelerId { get; set; }
        public string TravelerName { get; set; } = default!;
    }

    public class TripEmployeeDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; } = default!;
        public string Role { get; set; } = default!;
    }

    public class TripAssignmentDto
    {
        public Guid InventoryItemId { get; set; }
        public string ItemName { get; set; } = default!;
        public short AssignedQuantity { get; set; }
    }

    public class TripTimelineDto
    {
        public Guid Id { get; set; }
        public string Event { get; set; } = default!;
        public DateTime EventTime { get; set; }
        public string? Notes { get; set; }
    }

    public class AddTripTravelerDto 
    { 
        public Guid TravelerId { get; set; } 
    }
    public class AddTripEmployeeDto 
    { 
        public Guid EmployeeId { get; set; } 
        public byte RoleId { get; set; } 
    }



    public class AddTripAssignmentDto 
    { 
        public Guid InventoryItemId { get; set; }
       public short AssignedQuantity { get; set; } 
    }


    public class AddTimelineEventDto 
    { 
        public string Event { get; set; } = default!; 
        public DateTime EventTime { get; set; }
        public string? Notes { get; set; } 
    }
}
