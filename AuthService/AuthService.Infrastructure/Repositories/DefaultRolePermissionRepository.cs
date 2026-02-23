// ================================================================
// File: AuthService.Infrastructure/Repositories/DefaultRolePermissionRepository.cs
// ================================================================
using AuthService.Application.DTOs.DefaultRolePermissionDto;
using AuthService.Application.Interfaces.IRepositories;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace AuthService.Infrastructure.Repositories
{
    public class DefaultRolePermissionRepository(IConfiguration config)
        : IDefaultRolePermissionRepository
    {
        private readonly string _connectionString = config.GetConnectionString("Default")!;

        // ── GET ALL — grouped by RoleName ─────────────────────────
        public async Task<List<DefaultRolePermissionListDto>> GetAllDefaultsAsync()
        {
            var sql = @"
                SELECT
                    drp.Id,
                    drp.RoleName,
                    drp.PermissionId,
                    p.Code,
                    p.Description,
                    p.ControllerName,
                    p.HttpMethod,
                    drp.IsActive
                FROM DefaultRolePermissions drp
                INNER JOIN Permissions p ON p.Id = drp.PermissionId
                WHERE drp.IsDeleted = 0
                  AND p.IsDeleted   = 0
                ORDER BY drp.RoleName, p.Code";

            await using var connection = new SqlConnection(_connectionString);
            var rows = await connection.QueryAsync<dynamic>(sql);

            // Group by RoleName
            var grouped = rows
                .GroupBy(r => (string)r.RoleName)
                .Select(g => new DefaultRolePermissionListDto
                {
                    RoleName = g.Key,
                    Permissions = g.Select(r => new DefaultPermissionItemDto
                    {
                        Id = (Guid)r.Id,
                        PermissionId = (Guid)r.PermissionId,
                        Code = (string)r.Code,
                        Description = (string?)r.Description,
                        ControllerName = (string?)r.ControllerName,
                        HttpMethod = (string?)r.HttpMethod,
                        IsActive = (bool)r.IsActive
                    }).ToList()
                }).ToList();

            return grouped;
        }

        // ── ADD DEFAULT PERMISSIONS ────────────────────────────────
        public async Task AddDefaultPermissionsAsync(
            AddDefaultPermissionDto dto, Guid createdBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            foreach (var permissionId in dto.PermissionIds)
            {
                // Check permission exists
                var permExists = await connection.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(1) FROM Permissions
                    WHERE Id = @Id AND IsDeleted = 0",
                    new { Id = permissionId });

                if (permExists == 0)
                    throw new ArgumentException($"Permission {permissionId} not found");

                // Check if soft-deleted row exists → restore it
                var deletedExists = await connection.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(1) FROM DefaultRolePermissions
                    WHERE RoleName     = @RoleName
                      AND PermissionId = @PermissionId
                      AND IsDeleted    = 1",
                    new { dto.RoleName, PermissionId = permissionId });

                if (deletedExists > 0)
                {
                    await connection.ExecuteAsync(@"
                        UPDATE DefaultRolePermissions
                        SET IsDeleted  = 0,
                            IsActive   = 1,
                            DeletedOn  = NULL,
                            DeletedBy  = NULL,
                            ModifiedOn = GETUTCDATE(),
                            ModifiedBy = @CreatedBy
                        WHERE RoleName     = @RoleName
                          AND PermissionId = @PermissionId",
                        new { dto.RoleName, PermissionId = permissionId, CreatedBy = createdBy });
                    continue;
                }

                // Check already active — skip
                var activeExists = await connection.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(1) FROM DefaultRolePermissions
                    WHERE RoleName     = @RoleName
                      AND PermissionId = @PermissionId
                      AND IsDeleted    = 0",
                    new { dto.RoleName, PermissionId = permissionId });

                if (activeExists > 0) continue;

                // Fresh insert
                await connection.ExecuteAsync(@"
                    INSERT INTO DefaultRolePermissions
                        (RoleName, PermissionId, CreatedBy)
                    VALUES
                        (@RoleName, @PermissionId, @CreatedBy)",
                    new { dto.RoleName, PermissionId = permissionId, CreatedBy = createdBy });
            }
        }

        // ── REMOVE DEFAULT PERMISSIONS ────────────────────────────
        public async Task RemoveDefaultPermissionsAsync(
            RemoveDefaultPermissionDto dto, Guid deletedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            await connection.ExecuteAsync(@"
                UPDATE DefaultRolePermissions
                SET IsDeleted  = 1,
                    IsActive   = 0,
                    DeletedOn  = GETUTCDATE(),
                    DeletedBy  = @DeletedBy,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @DeletedBy
                WHERE RoleName      = @RoleName
                  AND PermissionId  IN @PermissionIds
                  AND IsDeleted     = 0",
                new
                {
                    dto.RoleName,
                    PermissionIds = dto.PermissionIds,
                    DeletedBy = deletedBy
                });
        }
    }
}