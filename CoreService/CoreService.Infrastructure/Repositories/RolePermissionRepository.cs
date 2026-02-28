using CoreService.Application.DTOs.RolePermissionDto;
using CoreService.Application.Interfaces.IRepositories;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CoreService.Infrastructure.Repositories
{
    public class RolePermissionRepository(IConfiguration config) : IRolePermissionRepository
    {
        private readonly string _connectionString = config.GetConnectionString("Default")!;

        public async Task<List<TenantRoleDto>> GetTenantRolesAsync(Guid tenantId)
        {
            var sql = @"
                SELECT
                    r.Id                                    AS RoleId,
                    r.Name  AS RoleName,
                    r.IsSystemRole,
                    r.IsActive,
                    COUNT(rp.PermissionId)                  AS AssignedPermissionsCount
                FROM Roles r
                LEFT JOIN RolePermissions rp
                    ON  rp.RoleId    = r.Id
                    AND rp.IsDeleted = 0
                WHERE r.TenantId  = @TenantId
                  AND r.IsDeleted = 0
                GROUP BY r.Id, r.Name, r.IsSystemRole, r.IsActive
                ORDER BY r.Name";

            await using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<TenantRoleDto>(sql, new { TenantId = tenantId });
            return result.ToList();
        }

        // ── GET PERMISSIONS OF A SPECIFIC ROLE ───────────────────
        // Returns both assigned AND available permissions so the
        // frontend can render a full checklist
        public async Task<RolePermissionsDto?> GetRolePermissionsAsync(Guid tenantId, Guid roleId)
        {
            // First verify role belongs to this tenant
            var roleSql = @"
                SELECT r.Id, r.Name AS RoleName, t.Name AS TenantName
                FROM Roles r
                INNER JOIN Tenants t ON t.Id = r.TenantId
                WHERE r.Id        = @RoleId
                  AND r.TenantId  = @TenantId
                  AND r.IsDeleted = 0";

            await using var connection = new SqlConnection(_connectionString);

            var role = await connection.QueryFirstOrDefaultAsync<dynamic>(
                roleSql, new { RoleId = roleId, TenantId = tenantId });

            if (role == null) return null;

            // Get assigned permissions
            var assignedSql = @"
                SELECT
                    p.Id            AS PermissionId,
                    p.Code,
                    p.Description,
                    p.ControllerName,
                    p.HttpMethod
                FROM RolePermissions rp
                INNER JOIN Permissions p ON p.Id = rp.PermissionId
                WHERE rp.RoleId    = @RoleId
                  AND rp.IsDeleted = 0
                  AND p.IsDeleted  = 0
                ORDER BY p.Code";

            var assigned = (await connection.QueryAsync<PermissionItemDto>(
                assignedSql, new { RoleId = roleId })).ToList();

            // Get permissions NOT yet assigned to this role
            var availableSql = @"
                SELECT
                    p.Id            AS PermissionId,
                    p.Code,
                    p.Description,
                    p.ControllerName,
                    p.HttpMethod
                FROM Permissions p
                WHERE p.IsDeleted = 0
                  AND p.IsActive  = 1
                  AND p.Id NOT IN (
                      SELECT rp.PermissionId
                      FROM RolePermissions rp
                      WHERE rp.RoleId    = @RoleId
                        AND rp.IsDeleted = 0
                  )
                ORDER BY p.Code";

            var available = (await connection.QueryAsync<PermissionItemDto>(
                availableSql, new { RoleId = roleId })).ToList();

            return new RolePermissionsDto
            {
                RoleId = role.Id,
                RoleName = role.RoleName,
                TenantName = role.TenantName,
                AssignedPermissions = assigned,
                AvailablePermissions = available
            };
        }

        // ── ASSIGN PERMISSIONS TO ROLE ────────────────────────────
        public async Task AssignPermissionsAsync(Guid roleId, List<Guid> permissionIds, Guid assignedBy)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            foreach (var permissionId in permissionIds)
            {
                // Skip if already assigned (idempotent)
                var exists = await connection.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(1) FROM RolePermissions
                    WHERE RoleId       = @RoleId
                      AND PermissionId = @PermissionId
                      AND IsDeleted    = 0",
                    new { RoleId = roleId, PermissionId = permissionId });

                if (exists > 0) continue;

                // Check if soft-deleted row exists → restore it
                var deletedExists = await connection.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(1) FROM RolePermissions
                    WHERE RoleId       = @RoleId
                      AND PermissionId = @PermissionId
                      AND IsDeleted    = 1",
                    new { RoleId = roleId, PermissionId = permissionId });

                if (deletedExists > 0)
                {
                    // Restore the soft-deleted row
                    await connection.ExecuteAsync(@"
                        UPDATE RolePermissions
                        SET IsDeleted  = 0,
                            IsActive   = 1,
                            DeletedOn  = NULL,
                            DeletedBy  = NULL,
                            ModifiedOn = GETUTCDATE(),
                            ModifiedBy = @AssignedBy
                        WHERE RoleId       = @RoleId
                          AND PermissionId = @PermissionId",
                        new { RoleId = roleId, PermissionId = permissionId, AssignedBy = assignedBy });
                }
                else
                {
                    // Fresh insert
                    await connection.ExecuteAsync(@"
                        INSERT INTO RolePermissions (RoleId, PermissionId, CreatedBy)
                        VALUES (@RoleId, @PermissionId, @AssignedBy)",
                        new { RoleId = roleId, PermissionId = permissionId, AssignedBy = assignedBy });
                }
            }
        }

        // ── REVOKE PERMISSIONS FROM ROLE ──────────────────────────
        public async Task RevokePermissionsAsync(Guid roleId, List<Guid> permissionIds, Guid revokedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            await connection.ExecuteAsync(@"
                UPDATE RolePermissions
                SET IsDeleted  = 1,
                    IsActive   = 0,
                    DeletedOn  = GETUTCDATE(),
                    DeletedBy  = @RevokedBy,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @RevokedBy
                WHERE RoleId       = @RoleId
                  AND PermissionId IN @PermissionIds
                  AND IsDeleted    = 0",
                new { RoleId = roleId, PermissionIds = permissionIds, RevokedBy = revokedBy });
        }

        public async Task<GlobalRevokeResultDto> GlobalRevokePermissionAsync(
    GlobalRevokeDto dto,
    Guid revokedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            var affectedTenants = new HashSet<string>();
            var processedCodes = new List<string>();
            var notFoundCodes = new List<string>();

            foreach (var code in dto.PermissionCodes)
            {
                var permission = await connection.QueryFirstOrDefaultAsync<dynamic>(@"
            SELECT Id FROM Permissions
            WHERE Code = @Code AND IsDeleted = 0",
                    new { Code = code.ToUpper() });

                if (permission == null)
                {
                    notFoundCodes.Add(code.ToUpper());
                    continue;
                }

                processedCodes.Add(code.ToUpper());
                Guid permissionId = (Guid)permission.Id;

                // Get affected tenant names before revoking
                var tenants = await connection.QueryAsync<string>(@"
            SELECT t.Name
            FROM RolePermissions rp
            INNER JOIN Roles r   ON r.Id  = rp.RoleId
            INNER JOIN Tenants t ON t.Id  = r.TenantId
            WHERE rp.PermissionId = @PermissionId
              AND r.Name          = @RoleName
              AND r.TenantId      IS NOT NULL
              AND rp.IsDeleted    = 0
              AND r.IsDeleted     = 0",
                    new { PermissionId = permissionId, dto.RoleName });

                foreach (var name in tenants) affectedTenants.Add(name);

                // Soft delete all matching RolePermissions rows
                await connection.ExecuteAsync(@"
            UPDATE rp
            SET rp.IsDeleted  = 1,
                rp.IsActive   = 0,
                rp.DeletedOn  = GETUTCDATE(),
                rp.DeletedBy  = @RevokedBy,
                rp.ModifiedOn = GETUTCDATE(),
                rp.ModifiedBy = @RevokedBy
            FROM RolePermissions rp
            INNER JOIN Roles r ON r.Id = rp.RoleId
            WHERE rp.PermissionId = @PermissionId
              AND r.Name          = @RoleName
              AND r.TenantId      IS NOT NULL
              AND rp.IsDeleted    = 0",
                    new { PermissionId = permissionId, dto.RoleName, RevokedBy = revokedBy });
            }

            return new GlobalRevokeResultDto
            {
                RoleName = dto.RoleName,
                TenantsAffected = affectedTenants.Count,
                TenantNames = affectedTenants.ToList(),
                ProcessedCodes = processedCodes,
                NotFoundCodes = notFoundCodes
            };
        }

        public async Task<GlobalAssignResultDto> GlobalAssignPermissionAsync(
    GlobalAssignDto dto,
    Guid assignedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            var assignedTenants = new HashSet<string>();
            var skippedTenants = new HashSet<string>();
            var processedCodes = new List<string>();
            var notFoundCodes = new List<string>();

            foreach (var code in dto.PermissionCodes)
            {
                // 1. Find permission
                var permission = await connection.QueryFirstOrDefaultAsync<dynamic>(@"
            SELECT Id, Code FROM Permissions
            WHERE Code      = @Code
              AND IsDeleted = 0
              AND IsActive  = 1",
                    new { Code = code.ToUpper() });

                if (permission == null)
                {
                    notFoundCodes.Add(code.ToUpper());
                    continue;
                }

                processedCodes.Add(code.ToUpper());
                Guid permissionId = (Guid)permission.Id;

                // 2. Get all tenant roles matching roleName
                var allRoles = (await connection.QueryAsync<dynamic>(@"
            SELECT r.Id AS RoleId, t.Name AS TenantName
            FROM Roles r
            INNER JOIN Tenants t ON t.Id = r.TenantId
            WHERE r.Name      = @RoleName
              AND r.TenantId  IS NOT NULL
              AND r.IsDeleted = 0
              AND t.IsDeleted = 0",
                    new { dto.RoleName })).ToList();

                foreach (var role in allRoles)
                {
                    Guid roleId = (Guid)role.RoleId;
                    string tenantName = (string)role.TenantName;

                    // Already active — skip
                    var alreadyActive = await connection.ExecuteScalarAsync<int>(@"
                SELECT COUNT(1) FROM RolePermissions
                WHERE RoleId       = @RoleId
                  AND PermissionId = @PermissionId
                  AND IsDeleted    = 0",
                        new { RoleId = roleId, PermissionId = permissionId });

                    if (alreadyActive > 0)
                    {
                        skippedTenants.Add(tenantName);
                        continue;
                    }

                    // Soft-deleted row exists — restore
                    var softDeleted = await connection.ExecuteScalarAsync<int>(@"
                SELECT COUNT(1) FROM RolePermissions
                WHERE RoleId       = @RoleId
                  AND PermissionId = @PermissionId
                  AND IsDeleted    = 1",
                        new { RoleId = roleId, PermissionId = permissionId });

                    if (softDeleted > 0)
                    {
                        await connection.ExecuteAsync(@"
                    UPDATE RolePermissions
                    SET IsDeleted  = 0,
                        IsActive   = 1,
                        DeletedOn  = NULL,
                        DeletedBy  = NULL,
                        ModifiedOn = GETUTCDATE(),
                        ModifiedBy = @AssignedBy
                    WHERE RoleId       = @RoleId
                      AND PermissionId = @PermissionId",
                            new { RoleId = roleId, PermissionId = permissionId, AssignedBy = assignedBy });
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                    INSERT INTO RolePermissions (RoleId, PermissionId, CreatedBy)
                    VALUES (@RoleId, @PermissionId, @AssignedBy)",
                            new { RoleId = roleId, PermissionId = permissionId, AssignedBy = assignedBy });
                    }

                    assignedTenants.Add(tenantName);
                }
            }

            return new GlobalAssignResultDto
            {
                RoleName = dto.RoleName,
                TenantsAssigned = assignedTenants.Count,
                TenantsSkipped = skippedTenants.Count,
                AssignedTenantNames = assignedTenants.ToList(),
                SkippedTenantNames = skippedTenants.ToList(),
                ProcessedCodes = processedCodes,
                NotFoundCodes = notFoundCodes
            };
        }
    }
}