// File: CoreService.Infrastructure/Repositories/PlatformUserRepository.cs
using CoreService.Application.DTOs.PlatformUserDto;
using CoreService.Application.Interfaces.IRepositories;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CoreService.Infrastructure.Repositories
{
    public class PlatformUserRepository(IConfiguration config) : IPlatformUserRepository
    {
        private readonly string _connectionString = config.GetConnectionString("Default")!;

        // Platform users = Users with TenantId IS NULL
        public async Task<List<PlatformUserListDto>> GetAllPlatformUsersAsync()
        {
            var sql = @"
                SELECT
                    u.Id        AS UserId,
                    u.Email,
                    u.Phone,
                    r.Name      AS RoleName,
                    u.IsActive,
                    u.IsBlocked,
                    u.LastLoginAt,
                    u.CreatedOn
                FROM Users u
                INNER JOIN UserRoles ur ON ur.UserId  = u.Id
                INNER JOIN Roles r      ON ur.RoleId  = r.Id
                WHERE u.TenantId  IS NULL
                  AND u.IsDeleted  = 0
                  AND ur.IsDeleted = 0
                  AND r.IsDeleted  = 0
                ORDER BY u.CreatedOn DESC";

            await using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<PlatformUserListDto>(sql);
            return result.ToList();
        }

        // ── GET BY ID ─────────────────────────────────────────────
        public async Task<PlatformUserDetailDto?> GetPlatformUserByIdAsync(Guid userId)
        {
            var sql = @"
                SELECT
                    u.Id        AS UserId,
                    u.Email,
                    u.Phone,
                    r.Name      AS RoleName,
                    u.IsActive,
                    u.IsBlocked,
                    u.LastLoginAt,
                    u.CreatedOn,
                    u.ModifiedOn
                FROM Users u
                INNER JOIN UserRoles ur ON ur.UserId  = u.Id
                INNER JOIN Roles r      ON ur.RoleId  = r.Id
                WHERE u.Id        = @UserId
                  AND u.TenantId IS NULL
                  AND u.IsDeleted  = 0
                  AND ur.IsDeleted = 0
                  AND r.IsDeleted  = 0";

            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<PlatformUserDetailDto>(
                sql, new { UserId = userId });
        }

        // ── CREATE PLATFORM USER ──────────────────────────────────
        public async Task<Guid> CreatePlatformUserAsync(CreatePlatformUserDto dto, Guid createdBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            // 1. Email must be unique
            var emailExists = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM Users WHERE Email = @Email AND IsDeleted = 0",
                new { dto.Email });
            if (emailExists > 0)
                throw new ArgumentException("Email already in use");

            // 2. Role must be a valid platform-level role (TenantId IS NULL)
            var roleId = await connection.QueryFirstOrDefaultAsync<Guid?>(
                @"SELECT Id FROM Roles
                  WHERE Name = @RoleName AND TenantId IS NULL AND IsDeleted = 0",
                new { dto.RoleName });
            if (roleId == null)
                throw new ArgumentException($"Platform role '{dto.RoleName}' not found");

            // 3. Insert user
            var userId = Guid.NewGuid();
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            await connection.ExecuteAsync(@"
                INSERT INTO Users (Id, TenantId, Email, PasswordHash, CreatedBy)
                VALUES (@UserId, NULL, @Email, @PasswordHash, @CreatedBy)",
                new { UserId = userId, dto.Email, PasswordHash = passwordHash, CreatedBy = createdBy });

            // 4. Assign role
            await connection.ExecuteAsync(@"
                INSERT INTO UserRoles (UserId, RoleId, TenantId, CreatedBy)
                VALUES (@UserId, @RoleId, NULL, @CreatedBy)",
                new { UserId = userId, RoleId = roleId, CreatedBy = createdBy });

            return userId;
        }

        // ── UPDATE ────────────────────────────────────────────────
        public async Task UpdatePlatformUserAsync(Guid userId, UpdatePlatformUserDto dto, Guid modifiedBy)
        {
            if (dto.Phone == null)
                throw new ArgumentException("No fields provided to update");

            await using var connection = new SqlConnection(_connectionString);

            var affected = await connection.ExecuteAsync(@"
                UPDATE Users
                SET Phone      = @Phone,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE Id       = @UserId
                  AND TenantId IS NULL
                  AND IsDeleted = 0",
                new { dto.Phone, ModifiedBy = modifiedBy, UserId = userId });

            if (affected == 0)
                throw new ArgumentException("Platform user not found");
        }

        // ── TOGGLE ACTIVE ─────────────────────────────────────────
        public async Task TogglePlatformUserActiveAsync(Guid userId, Guid modifiedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            var affected = await connection.ExecuteAsync(@"
                UPDATE Users
                SET IsActive   = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE Id       = @UserId
                  AND TenantId IS NULL
                  AND IsDeleted = 0",
                new { UserId = userId, ModifiedBy = modifiedBy });

            if (affected == 0)
                throw new ArgumentException("Platform user not found");
        }

        // ── SOFT DELETE ───────────────────────────────────────────
        public async Task SoftDeletePlatformUserAsync(Guid userId, Guid deletedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            // Prevent deleting yourself
            if (userId == deletedBy)
                throw new ArgumentException("You cannot delete your own account");

            var affected = await connection.ExecuteAsync(@"
                UPDATE Users
                SET IsDeleted  = 1,
                    IsActive   = 0,
                    DeletedOn  = GETUTCDATE(),
                    DeletedBy  = @DeletedBy,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @DeletedBy
                WHERE Id       = @UserId
                  AND TenantId IS NULL
                  AND IsDeleted = 0",
                new { UserId = userId, DeletedBy = deletedBy });

            if (affected == 0)
                throw new ArgumentException("Platform user not found");
        }
    }
}