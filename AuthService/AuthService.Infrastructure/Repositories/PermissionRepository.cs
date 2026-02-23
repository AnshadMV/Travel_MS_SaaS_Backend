using AuthService.Application.DTOs.Permission;
using AuthService.Application.DTOs.PermissionDto;
using AuthService.Application.Interfaces.IRepositories;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace AuthService.Infrastructure.Repositories
{
    public class PermissionRepository(IConfiguration config) : IPermissionRepository
    {
        private readonly string _connectionString = config.GetConnectionString("Default")!;

        // ── GET ALL ───────────────────────────────────────────────
        public async Task<List<PermissionListDto>> GetAllPermissionsAsync()
        {
            var sql = @"
                SELECT
                    Id,
                    Code,
                    Description,
                    ControllerName,
                    ActionName,
                    HttpMethod,
                    IsActive,
                    CreatedOn
                FROM Permissions
                WHERE IsDeleted = 0
                ORDER BY Code ASC";

            await using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<PermissionListDto>(sql);
            return result.ToList();
        }

        // ── GET BY ID ─────────────────────────────────────────────
        public async Task<PermissionDetailDto?> GetPermissionByIdAsync(Guid id)
        {
            var sql = @"
                SELECT
                    p.Id,
                    p.Code,
                    p.Description,
                    p.ControllerName,
                    p.ActionName,
                    p.HttpMethod,
                    p.IsActive,
                    p.CreatedOn,
                    p.ModifiedOn,
                    COUNT(rp.RoleId) AS AssignedRolesCount
                FROM Permissions p
                LEFT JOIN RolePermissions rp
                    ON rp.PermissionId = p.Id
                    AND rp.IsDeleted   = 0
                WHERE p.Id        = @Id
                  AND p.IsDeleted = 0
                GROUP BY
                    p.Id, p.Code, p.Description,
                    p.ControllerName, p.ActionName, p.HttpMethod,
                    p.IsActive, p.CreatedOn, p.ModifiedOn";

            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<PermissionDetailDto>(
                sql, new { Id = id });
        }

        // ── CREATE ────────────────────────────────────────────────
        public async Task<Guid> CreatePermissionAsync(CreatePermissionDto dto, Guid createdBy)
        {
            // Check duplicate Code
            var checkSql = @"
                SELECT COUNT(1) FROM Permissions
                WHERE Code = @Code AND IsDeleted = 0";

            await using var connection = new SqlConnection(_connectionString);

            var exists = await connection.ExecuteScalarAsync<int>(
                checkSql, new { dto.Code });

            if (exists > 0)
                throw new ArgumentException($"Permission code '{dto.Code}' already exists");

            var newId = Guid.NewGuid();

            var sql = @"
                INSERT INTO Permissions
                    (Id, Code, Description, ControllerName, ActionName, HttpMethod, CreatedBy)
                VALUES
                    (@Id, @Code, @Description, @ControllerName, @ActionName, @HttpMethod, @CreatedBy)";

            await connection.ExecuteAsync(sql, new
            {
                Id = newId,
                dto.Code,
                dto.Description,
                dto.ControllerName,
                dto.ActionName,
                dto.HttpMethod,
                CreatedBy = createdBy
            });

            return newId;
        }

        // ── UPDATE ────────────────────────────────────────────────
        public async Task UpdatePermissionAsync(Guid id, UpdatePermissionDto dto, Guid modifiedBy)
        {
            var sql = @"
                UPDATE Permissions
                SET
                    Description    = COALESCE(@Description,    Description),
                    ControllerName = COALESCE(@ControllerName, ControllerName),
                    ActionName     = COALESCE(@ActionName,     ActionName),
                    HttpMethod     = COALESCE(@HttpMethod,     HttpMethod),
                    ModifiedOn     = GETUTCDATE(),
                    ModifiedBy     = @ModifiedBy
                WHERE Id        = @Id
                  AND IsDeleted = 0";

            await using var connection = new SqlConnection(_connectionString);
            var affected = await connection.ExecuteAsync(sql, new
            {
                Id = id,
                dto.Description,
                dto.ControllerName,
                dto.ActionName,
                dto.HttpMethod,
                ModifiedBy = modifiedBy
            });

            if (affected == 0)
                throw new ArgumentException("Permission not found");
        }

        // ── SOFT DELETE ───────────────────────────────────────────
        public async Task SoftDeletePermissionAsync(Guid id, Guid deletedBy)
        {
            var sql = @"
                UPDATE Permissions
                SET
                    IsDeleted  = 1,
                    IsActive   = 0,
                    DeletedOn  = GETUTCDATE(),
                    DeletedBy  = @DeletedBy,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @DeletedBy
                WHERE Id        = @Id
                  AND IsDeleted = 0";

            await using var connection = new SqlConnection(_connectionString);
            var affected = await connection.ExecuteAsync(sql, new { Id = id, DeletedBy = deletedBy });

            if (affected == 0)
                throw new ArgumentException("Permission not found");
        }

        // ── TOGGLE ACTIVE ─────────────────────────────────────────
        public async Task TogglePermissionActiveAsync(Guid id, Guid modifiedBy)
        {
            var sql = @"
                UPDATE Permissions
                SET
                    IsActive   = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE Id        = @Id
                  AND IsDeleted = 0";

            await using var connection = new SqlConnection(_connectionString);
            var affected = await connection.ExecuteAsync(sql, new { Id = id, ModifiedBy = modifiedBy });

            if (affected == 0)
                throw new ArgumentException("Permission not found");
        }
    }
}