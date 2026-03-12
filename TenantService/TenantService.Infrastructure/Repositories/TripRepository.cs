
using Dapper;
using TenantService.Application.DTOs.TripDto;
using TenantService.Application.Interfaces.IRepositories;
using TenantService.Infrastructure.Dapper;

namespace TenantService.Infrastructure.Repositories
{
   public class TripRepository(DapperContext ctx) : ITripRepository
    {
        public async Task<List<TripListDto>> GetAllAsync(Guid tenantId)
        {
            using var conn = ctx.CreateConnection();
            return (await conn.QueryAsync<TripListDto>(@"
            SELECT t.Id, pk.Name AS PackageName, t.StartDate, t.EndDate,
                   ts.Name AS Status,
                   (SELECT COUNT(1) FROM TripTravelers tt WHERE tt.TripId=t.Id AND tt.IsDeleted=0) AS TravelerCount
            FROM Trips t
            INNER JOIN Packages pk ON t.PackageId=pk.Id
            INNER JOIN TripStatuses ts ON t.StatusId=ts.Id
            WHERE t.TenantId=@TenantId AND t.IsDeleted=0
            ORDER BY t.StartDate DESC",
                new { TenantId = tenantId })).ToList();
        }

        public async Task<TripDetailDto?> GetByIdAsync(Guid tenantId, Guid id)
        {
            using var conn = ctx.CreateConnection();

            var trip = await conn.QueryFirstOrDefaultAsync<TripDetailDto>(@"
            SELECT t.Id, pk.Name AS PackageName, t.StartDate, t.EndDate,
                   ts.Name AS Status,
                   (SELECT COUNT(1) FROM TripTravelers tt WHERE tt.TripId=t.Id AND tt.IsDeleted=0) AS TravelerCount
            FROM Trips t
            INNER JOIN Packages pk ON t.PackageId=pk.Id
            INNER JOIN TripStatuses ts ON t.StatusId=ts.Id
            WHERE t.TenantId=@TenantId AND t.Id=@Id AND t.IsDeleted=0",
                new { TenantId = tenantId, Id = id });

            if (trip == null) return null;

            trip.Travelers = (await conn.QueryAsync<TripTravelerDto>(@"
            SELECT tt.TravelerId, tr.Name AS TravelerName
            FROM TripTravelers tt INNER JOIN Travelers tr ON tt.TravelerId=tr.Id
            WHERE tt.TripId=@Id AND tt.IsDeleted=0", new { Id = id })).ToList();

            trip.Employees = (await conn.QueryAsync<TripEmployeeDto>(@"
            SELECT te.EmployeeId, e.Name AS EmployeeName, er.Name AS Role
            FROM TripEmployees te
            INNER JOIN Employees e ON te.EmployeeId=e.Id
            INNER JOIN EmployeeRoles er ON te.RoleId=er.Id
            WHERE te.TripId=@Id AND te.IsDeleted=0", new { Id = id })).ToList();

            trip.Assignments = (await conn.QueryAsync<TripAssignmentDto>(@"
            SELECT ta.InventoryItemId, ii.Name AS ItemName, ta.AssignedQuantity
            FROM TripAssignments ta INNER JOIN InventoryItems ii ON ta.InventoryItemId=ii.Id
            WHERE ta.TripId=@Id AND ta.IsDeleted=0", new { Id = id })).ToList();

            trip.Timeline = (await conn.QueryAsync<TripTimelineDto>(@"
            SELECT Id, Event, EventTime, Notes
            FROM TripTimelineLogs
            WHERE TripId=@Id AND IsDeleted=0
            ORDER BY EventTime", new { Id = id })).ToList();

            return trip;
        }

        public async Task<Guid> CreateAsync(Guid tenantId, CreateTripDto dto, Guid createdBy)
        {
            var id = Guid.NewGuid();
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            INSERT INTO Trips (Id,TenantId,PackageId,StartDate,EndDate,StatusId,CreatedBy)
            VALUES (@Id,@TenantId,@PackageId,@StartDate,@EndDate,1,@CreatedBy)",
                new { Id = id, TenantId = tenantId, dto.PackageId, dto.StartDate, dto.EndDate, CreatedBy = createdBy });
            return id;
        }

        public async Task UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE Trips SET StatusId=@StatusId, ModifiedOn=GETUTCDATE(), ModifiedBy=@ModifiedBy
            WHERE TenantId=@TenantId AND Id=@Id AND IsDeleted=0",
                new { StatusId = statusId, ModifiedBy = modifiedBy, TenantId = tenantId, Id = id });
        }

        public async Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE Trips SET IsDeleted=1, DeletedOn=GETUTCDATE(), DeletedBy=@DeletedBy
            WHERE TenantId=@TenantId AND Id=@Id",
                new { DeletedBy = deletedBy, TenantId = tenantId, Id = id });
        }

        public async Task AddTravelerAsync(Guid tenantId, Guid tripId, AddTripTravelerDto dto, Guid createdBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            INSERT INTO TripTravelers (Id,TenantId,TripId,TravelerId,CreatedBy)
            VALUES (NEWID(),@TenantId,@TripId,@TravelerId,@CreatedBy)",
                new { TenantId = tenantId, TripId = tripId, dto.TravelerId, CreatedBy = createdBy });
        }

        public async Task RemoveTravelerAsync(Guid tenantId, Guid tripId, Guid travelerId, Guid deletedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE TripTravelers SET IsDeleted=1, DeletedBy=@DeletedBy, DeletedOn=GETUTCDATE()
            WHERE TripId=@TripId AND TravelerId=@TravelerId AND TenantId=@TenantId",
                new { DeletedBy = deletedBy, TripId = tripId, TravelerId = travelerId, TenantId = tenantId });
        }

        public async Task AddEmployeeAsync(Guid tenantId, Guid tripId, AddTripEmployeeDto dto, Guid createdBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            INSERT INTO TripEmployees (Id,TenantId,TripId,EmployeeId,RoleId,CreatedBy)
            VALUES (NEWID(),@TenantId,@TripId,@EmployeeId,@RoleId,@CreatedBy)",
                new { TenantId = tenantId, TripId = tripId, dto.EmployeeId, dto.RoleId, CreatedBy = createdBy });
        }

        public async Task RemoveEmployeeAsync(Guid tenantId, Guid tripId, Guid employeeId, Guid deletedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE TripEmployees SET IsDeleted=1, DeletedBy=@DeletedBy, DeletedOn=GETUTCDATE()
            WHERE TripId=@TripId AND EmployeeId=@EmployeeId AND TenantId=@TenantId",
                new { DeletedBy = deletedBy, TripId = tripId, EmployeeId = employeeId, TenantId = tenantId });
        }

        public async Task AddAssignmentAsync(Guid tenantId, Guid tripId, AddTripAssignmentDto dto, Guid createdBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            INSERT INTO TripAssignments (Id,TenantId,TripId,InventoryItemId,AssignedQuantity,CreatedBy)
            VALUES (NEWID(),@TenantId,@TripId,@InventoryItemId,@AssignedQuantity,@CreatedBy)",
                new { TenantId = tenantId, TripId = tripId, dto.InventoryItemId, dto.AssignedQuantity, CreatedBy = createdBy });
        }

        public async Task AddTimelineEventAsync(Guid tenantId, Guid tripId, AddTimelineEventDto dto, Guid createdBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            INSERT INTO TripTimelineLogs (Id,TenantId,TripId,Event,EventTime,Notes,CreatedBy)
            VALUES (NEWID(),@TenantId,@TripId,@Event,@EventTime,@Notes,@CreatedBy)",
                new { TenantId = tenantId, TripId = tripId, dto.Event, dto.EventTime, dto.Notes, CreatedBy = createdBy });
        }
    }
}
