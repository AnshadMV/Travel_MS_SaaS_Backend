using CoreService.Application.DTOs.StaffDto;
using CoreService.Application.Interfaces.IRepositories;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace CoreService.Infrastructure.Repositories
{
    public class StaffRepository(IConfiguration config) : IStaffRepository
    {
        private readonly string _connectionString = config.GetConnectionString("Default")!;

        // ── CREATE GUIDE ──────────────────────────────────────────
        public async Task<Guid> CreateStaffAsync(
            Guid tenantId, string roleName, CreateGuideDto dto, Guid createdBy)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            await using var connection = new SqlConnection(_connectionString);

            var result = await connection.QuerySingleAsync<Guid>(
                "sp_CreateStaffUser",
                new
                {
                    TenantId = tenantId,
                    RoleName = roleName,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    PasswordHash = passwordHash,
                    CreatedBy = createdBy
                },
                commandType: CommandType.StoredProcedure);

            return result;
        }

        // ── CREATE TRAVELER ───────────────────────────────────────
        public async Task<Guid> CreateTravelerAsync(
            Guid tenantId, CreateTravelerDto dto, Guid createdBy)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            await using var connection = new SqlConnection(_connectionString);

            var result = await connection.QuerySingleAsync<Guid>(
                "sp_CreateStaffUser",
                new
                {
                    TenantId = tenantId,
                    RoleName = "Traveler",
                    Email = dto.Email,
                    Phone = dto.Phone,
                    PasswordHash = passwordHash,
                    CreatedBy = createdBy
                },
                commandType: CommandType.StoredProcedure);

            return result;
        }

        // ── GET STAFF BY ROLE ─────────────────────────────────────
        public async Task<List<StaffListDto>> GetStaffByRoleAsync(Guid tenantId, string roleName)
        {
            var sql = @"
                SELECT
                    u.Id        AS UserId,
                    u.Email,
                    u.Phone,
                    r.Name      AS RoleName,
                    u.IsActive,
                    u.IsBlocked,
                    u.CreatedOn
                FROM Users u
                INNER JOIN UserRoles ur ON ur.UserId   = u.Id
                INNER JOIN Roles r      ON ur.RoleId   = r.Id
                WHERE u.TenantId   = @TenantId
                  AND r.Name       = @RoleName
                  AND u.IsDeleted  = 0
                  AND ur.IsDeleted = 0
                  AND r.IsDeleted  = 0
                ORDER BY u.CreatedOn DESC";

            await using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<StaffListDto>(
                sql, new { TenantId = tenantId, RoleName = roleName });

            return result.ToList();
        }

        // ── GET STAFF BY ID ───────────────────────────────────────
        public async Task<StaffDetailDto?> GetStaffByIdAsync(Guid tenantId, Guid userId)
        {
            var sql = @"
                SELECT
                    u.Id        AS UserId,
                    u.Email,
                    u.Phone,
                    r.Name      AS RoleName,
                    u.IsActive,
                    u.IsBlocked,
                    u.CreatedOn,
                    u.LastLoginAt,
                    u.ModifiedOn
                FROM Users u
                INNER JOIN UserRoles ur ON ur.UserId   = u.Id
                INNER JOIN Roles r      ON ur.RoleId   = r.Id
                WHERE u.Id         = @UserId
                  AND u.TenantId   = @TenantId
                  AND u.IsDeleted  = 0
                  AND ur.IsDeleted = 0
                  AND r.IsDeleted  = 0";

            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<StaffDetailDto>(
                sql, new { UserId = userId, TenantId = tenantId });
        }

        // ── UPDATE STAFF ──────────────────────────────────────────
        public async Task UpdateStaffAsync(
            Guid tenantId, Guid userId, UpdateStaffDto dto, Guid modifiedBy)
        {
            // Guard: must belong to this tenant
            var exists = await connection_check(tenantId, userId);
            if (!exists) throw new ArgumentException("Staff member not found in this tenant");

            if (dto.Phone == null)
                throw new ArgumentException("No fields provided to update");

            await using var connection = new SqlConnection(_connectionString);

            await connection.ExecuteAsync(@"
                UPDATE Users
                SET Phone      = CASE WHEN @Phone IS NOT NULL THEN @Phone ELSE Phone END,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE Id       = @UserId
                  AND TenantId = @TenantId
                  AND IsDeleted = 0",
                new { Phone = dto.Phone, ModifiedBy = modifiedBy, UserId = userId, TenantId = tenantId });
        }

        // ── SOFT DELETE ───────────────────────────────────────────
        public async Task SoftDeleteStaffAsync(Guid tenantId, Guid userId, Guid deletedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            var affected = await connection.ExecuteAsync(@"
                UPDATE Users
                SET IsDeleted  = 1,
                    IsActive   = 0,
                    DeletedOn  = GETUTCDATE(),
                    DeletedBy  = @DeletedBy,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @DeletedBy
                WHERE Id       = @UserId
                  AND TenantId = @TenantId
                  AND IsDeleted = 0",
                new { UserId = userId, TenantId = tenantId, DeletedBy = deletedBy });

            if (affected == 0)
                throw new ArgumentException("Staff member not found in this tenant");
        }

        // ── TOGGLE ACTIVE (block/unblock) ─────────────────────────
        public async Task ToggleStaffActiveAsync(Guid tenantId, Guid userId, Guid modifiedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            var affected = await connection.ExecuteAsync(@"
                UPDATE Users
                SET IsActive   = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE Id       = @UserId
                  AND TenantId = @TenantId
                  AND IsDeleted = 0",
                new { UserId = userId, TenantId = tenantId, ModifiedBy = modifiedBy });

            if (affected == 0)
                throw new ArgumentException("Staff member not found in this tenant");
        }

        // ── PRIVATE HELPER ────────────────────────────────────────
        private async Task<bool> connection_check(Guid tenantId, Guid userId)
        {
            await using var connection = new SqlConnection(_connectionString);
            var count = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM Users WHERE Id = @UserId AND TenantId = @TenantId AND IsDeleted = 0",
                new { UserId = userId, TenantId = tenantId });
            return count > 0;
        }
    }
}