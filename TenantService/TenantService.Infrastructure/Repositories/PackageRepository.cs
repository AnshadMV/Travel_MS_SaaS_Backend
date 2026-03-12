
using Dapper;
using TenantService.Application.DTOs.PackageDto;
using TenantService.Application.Interfaces.IRepositories;
using TenantService.Infrastructure.Dapper;


namespace TenantService.Infrastructure.Repositories
{
   
    public class PackageRepository(DapperContext ctx) : IPackageRepository
    {
        public async Task<List<PackageListDto>> GetAllAsync(Guid tenantId)
        {
            var sql = @"
            SELECT p.Id, p.Name, p.BasePrice, p.DurationDays,
                   ps.Name AS Status, p.Version, p.CreatedOn
            FROM Packages p
            INNER JOIN PackageStatuses ps ON p.StatusId = ps.Id
            WHERE p.TenantId = @TenantId AND p.IsDeleted = 0
            ORDER BY p.CreatedOn DESC";
            using var conn = ctx.CreateConnection();
            return (await conn.QueryAsync<PackageListDto>(sql, new { TenantId = tenantId })).ToList();
        }

        public async Task<PackageDetailDto?> GetByIdAsync(Guid tenantId, Guid id)
        {
            using var conn = ctx.CreateConnection();

            var sql = @"
            SELECT p.Id, p.Name, p.Description, p.BasePrice, p.DurationDays,
                   ps.Name AS Status, p.Version
            FROM Packages p
            INNER JOIN PackageStatuses ps ON p.StatusId = ps.Id
            WHERE p.TenantId = @TenantId AND p.Id = @Id AND p.IsDeleted = 0";

            var pkg = await conn.QueryFirstOrDefaultAsync<PackageDetailDto>(sql, new { TenantId = tenantId, Id = id });
            if (pkg == null) return null;

            // Load related lists
            pkg.Places = (await conn.QueryAsync<string>(
                "SELECT PlaceName FROM PackagePlaces WHERE PackageId = @Id AND IsDeleted = 0 ORDER BY DayNumber",
                new { Id = id })).ToList();

            pkg.Inclusions = (await conn.QueryAsync<string>(
                "SELECT Description FROM PackageInclusions WHERE PackageId = @Id AND IsDeleted = 0",
                new { Id = id })).ToList();

            pkg.Exclusions = (await conn.QueryAsync<string>(
                "SELECT Description FROM PackageExclusions WHERE PackageId = @Id AND IsDeleted = 0",
                new { Id = id })).ToList();

            return pkg;
        }

        public async Task<Guid> CreateAsync(Guid tenantId, CreatePackageDto dto, Guid createdBy)
        {
            var id = Guid.NewGuid();
            using var conn = ctx.CreateConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            await conn.ExecuteAsync(@"
            INSERT INTO Packages (Id,TenantId,Name,Description,BasePrice,DurationDays,StatusId,CreatedBy)
            VALUES (@Id,@TenantId,@Name,@Description,@BasePrice,@DurationDays,@StatusId,@CreatedBy)",
                new { Id = id, TenantId = tenantId, dto.Name, dto.Description, dto.BasePrice, dto.DurationDays, dto.StatusId, CreatedBy = createdBy },
                tx);

            // Insert places
            if (dto.Places?.Any() == true)
            {
                byte day = 1;
                foreach (var place in dto.Places)
                {
                    await conn.ExecuteAsync(
                        "INSERT INTO PackagePlaces (Id,PackageId,TenantId,PlaceName,DayNumber) VALUES (NEWID(),@PackageId,@TenantId,@PlaceName,@DayNumber)",
                        new { PackageId = id, TenantId = tenantId, PlaceName = place, DayNumber = day++ }, tx);
                }
            }

            // Insert inclusions
            if (dto.Inclusions?.Any() == true)
                foreach (var inc in dto.Inclusions)
                    await conn.ExecuteAsync(
                        "INSERT INTO PackageInclusions (Id,PackageId,TenantId,Description) VALUES (NEWID(),@PackageId,@TenantId,@Description)",
                        new { PackageId = id, TenantId = tenantId, Description = inc }, tx);

            // Insert exclusions
            if (dto.Exclusions?.Any() == true)
                foreach (var exc in dto.Exclusions)
                    await conn.ExecuteAsync(
                        "INSERT INTO PackageExclusions (Id,PackageId,TenantId,Description) VALUES (NEWID(),@PackageId,@TenantId,@Description)",
                        new { PackageId = id, TenantId = tenantId, Description = exc }, tx);

            tx.Commit();
            return id;
        }

        public async Task UpdateAsync(Guid tenantId, Guid id, UpdatePackageDto dto, Guid modifiedBy)
        {
            var sql = @"
            UPDATE Packages SET
                Name         = COALESCE(@Name, Name),
                Description  = COALESCE(@Description, Description),
                BasePrice    = COALESCE(@BasePrice, BasePrice),
                DurationDays = COALESCE(@DurationDays, DurationDays),
                Version      = Version + 1,
                ModifiedOn   = GETUTCDATE(),
                ModifiedBy   = @ModifiedBy
            WHERE TenantId = @TenantId AND Id = @Id AND IsDeleted = 0";
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(sql, new { dto.Name, dto.Description, dto.BasePrice, dto.DurationDays, ModifiedBy = modifiedBy, TenantId = tenantId, Id = id });
        }

        public async Task UpdateStatusAsync(Guid tenantId, Guid id, byte statusId, Guid modifiedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE Packages SET StatusId=@StatusId, ModifiedOn=GETUTCDATE(), ModifiedBy=@ModifiedBy
            WHERE TenantId=@TenantId AND Id=@Id AND IsDeleted=0",
                new { StatusId = statusId, ModifiedBy = modifiedBy, TenantId = tenantId, Id = id });
        }

        public async Task SoftDeleteAsync(Guid tenantId, Guid id, Guid deletedBy)
        {
            using var conn = ctx.CreateConnection();
            await conn.ExecuteAsync(@"
            UPDATE Packages SET IsDeleted=1, DeletedOn=GETUTCDATE(), DeletedBy=@DeletedBy
            WHERE TenantId=@TenantId AND Id=@Id AND IsDeleted=0",
                new { DeletedBy = deletedBy, TenantId = tenantId, Id = id });
        }
    }
}
