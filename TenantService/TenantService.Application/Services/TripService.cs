namespace TenantService.Application.Services
{
    using TenantService.Application.DTOs.Common;
    using TenantService.Application.DTOs.TripDto;
    using TenantService.Application.Interfaces.IRepositories;
    using TenantService.Application.Interfaces.IServices;
    public class TripService(ITripRepository repository) : ITripService
    {
        private readonly ITripRepository _repo = repository;

        public async Task<GeneralResponseDto<List<TripListDto>>> GetAllAsync(Guid tenantId)
        {
            var data = await _repo.GetAllAsync(tenantId);
            return GeneralResponseDto<List<TripListDto>>.Ok(200, "Trips fetched", data);
        }

        public async Task<GeneralResponseDto<TripDetailDto>> GetByIdAsync(Guid tenantId, Guid id)
        {
            var data = await _repo.GetByIdAsync(tenantId, id);
            if (data == null) return GeneralResponseDto<TripDetailDto>.Failure(404, "Trip not found");
            return GeneralResponseDto<TripDetailDto>.Ok(200, "Trip fetched", data);
        }

        public async Task<GeneralResponseDto<string>> CreateAsync(Guid tenantId, CreateTripDto dto, Guid createdBy)
        {
            var id = await _repo.CreateAsync(tenantId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(201, "Trip created", id.ToString());
        }

        public async Task<GeneralResponseDto<string>> UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy)
        {
            await _repo.UpdateStatusAsync(tenantId, id, statusId, modifiedBy);
            return GeneralResponseDto<string>.Ok(200, "Trip status updated");
        }

        public async Task<GeneralResponseDto<string>> DeleteAsync(Guid tenantId, Guid id, Guid deletedBy)
        {
            await _repo.SoftDeleteAsync(tenantId, id, deletedBy);
            return GeneralResponseDto<string>.Ok(200, "Trip deleted");
        }

        public async Task<GeneralResponseDto<string>> AddTravelerAsync(Guid tenantId, Guid tripId, AddTripTravelerDto dto, Guid createdBy)
        {
            await _repo.AddTravelerAsync(tenantId, tripId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(200, "Traveler added to trip");
        }

        public async Task<GeneralResponseDto<string>> RemoveTravelerAsync(Guid tenantId, Guid tripId, Guid travelerId, Guid deletedBy)
        {
            await _repo.RemoveTravelerAsync(tenantId, tripId, travelerId, deletedBy);
            return GeneralResponseDto<string>.Ok(200, "Traveler removed from trip");
        }

        public async Task<GeneralResponseDto<string>> AddEmployeeAsync(Guid tenantId, Guid tripId, AddTripEmployeeDto dto, Guid createdBy)
        {
            await _repo.AddEmployeeAsync(tenantId, tripId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(200, "Employee assigned to trip");
        }

        public async Task<GeneralResponseDto<string>> RemoveEmployeeAsync(Guid tenantId, Guid tripId, Guid employeeId, Guid deletedBy)
        {
            await _repo.RemoveEmployeeAsync(tenantId, tripId, employeeId, deletedBy);
            return GeneralResponseDto<string>.Ok(200, "Employee removed from trip");
        }

        public async Task<GeneralResponseDto<string>> AddAssignmentAsync(Guid tenantId, Guid tripId, AddTripAssignmentDto dto, Guid createdBy)
        {
            await _repo.AddAssignmentAsync(tenantId, tripId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(200, "Inventory assigned to trip");
        }

        public async Task<GeneralResponseDto<string>> AddTimelineEventAsync(Guid tenantId, Guid tripId, AddTimelineEventDto dto, Guid createdBy)
        {
            await _repo.AddTimelineEventAsync(tenantId, tripId, dto, createdBy);
            return GeneralResponseDto<string>.Ok(200, "Timeline event added");
        }
    }
}