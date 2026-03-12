using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenantService.Application.DTOs.TripDto;
using TenantService.Application.DTOs.Common;

namespace TenantService.Application.Interfaces.IServices
{
    public interface ITripService
    {
        Task<GeneralResponseDto<List<TripListDto>>> GetAllAsync(Guid tenantId);
        Task<GeneralResponseDto<TripDetailDto>> GetByIdAsync(Guid tenantId, Guid id);
        Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreateTripDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy);
        Task<GeneralResponseDto<string>> DeleteAsync(Guid tenantId, Guid id, Guid deletedBy);
        Task<GeneralResponseDto<string>> AddTravelerAsync(Guid tenantId, Guid tripId, AddTripTravelerDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> RemoveTravelerAsync(Guid tenantId, Guid tripId, Guid travelerId, Guid deletedBy);
        Task<GeneralResponseDto<string>> AddEmployeeAsync(Guid tenantId, Guid tripId, AddTripEmployeeDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> RemoveEmployeeAsync(Guid tenantId, Guid tripId, Guid employeeId, Guid deletedBy);
        Task<GeneralResponseDto<string>> AddAssignmentAsync(Guid tenantId, Guid tripId, AddTripAssignmentDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> AddTimelineEventAsync(Guid tenantId, Guid tripId, AddTimelineEventDto dto, Guid createdBy);
    }
}
