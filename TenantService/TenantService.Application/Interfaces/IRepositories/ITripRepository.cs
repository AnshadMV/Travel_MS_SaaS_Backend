using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TenantService.Application.Interfaces.IRepositories
{
    using TenantService.Application.DTOs.TripDto;
    public interface ITripRepository
    {
        Task<List<TripListDto>> GetAllAsync(Guid tenantId);
        Task<TripDetailDto?> GetByIdAsync(Guid tenantId, Guid id);
        Task<Guid> CreateAsync(Guid tenantId, CreateTripDto dto, Guid createdBy);
        Task UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy);
        Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy);

        // Participants
        Task AddTravelerAsync(Guid tenantId, Guid tripId, AddTripTravelerDto dto, Guid createdBy);
        Task RemoveTravelerAsync(Guid tenantId, Guid tripId, Guid travelerId, Guid deletedBy);
        Task AddEmployeeAsync(Guid tenantId, Guid tripId, AddTripEmployeeDto dto, Guid createdBy);
        Task RemoveEmployeeAsync(Guid tenantId, Guid tripId, Guid employeeId, Guid deletedBy);
        Task AddAssignmentAsync(Guid tenantId, Guid tripId, AddTripAssignmentDto dto, Guid createdBy);
        Task AddTimelineEventAsync(Guid tenantId, Guid tripId, AddTimelineEventDto dto, Guid createdBy);
    }
}

