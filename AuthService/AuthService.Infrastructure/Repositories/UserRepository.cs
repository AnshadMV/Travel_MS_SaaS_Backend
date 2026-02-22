using AuthService.Application.DTOs.AuthDto;
using AuthService.Application.DTOs.TenantDto;
using AuthService.Application.Interfaces.IRepositories;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Dapper;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Infrastructure.Repositories
{
    public class UserRepository(DapperContext context) : IUserRepository
    {
        private readonly DapperContext _context = context;

        public async Task<LoginCheckDto?> GetLoginCheckAsync(string email)
        {
            var sql = @"
        SELECT
            u.Id            AS UserId,
            u.TenantId,
            u.Email,
            u.PasswordHash,
            u.IsActive      AS UserIsActive,
            u.IsBlocked,

            -- Tenant fields (NULL for platform users)
            t.IsActive      AS TenantIsActive,
            t.IsDeleted     AS TenantIsDeleted,

            -- Latest active subscription end date (NULL for platform users)
            (
                SELECT TOP 1 s.PlanEndOn
                FROM TenantSubscriptions s
                WHERE s.TenantId  = u.TenantId
                  AND s.IsActive  = 1
                  AND s.IsDeleted = 0
                  AND s.StatusId  = 1
                ORDER BY s.PlanEndOn DESC
            ) AS SubscriptionEndDate

        FROM Users u
        LEFT JOIN Tenants t ON u.TenantId = t.Id
        WHERE u.Email     = @Email
          AND u.IsDeleted = 0";

            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<LoginCheckDto>(sql, new { Email = email });
        }

        public async Task<Users?> GetByEmailAsync(string email)
        {
            var sql = @"
                    SELECT TOP 1 * FROM Users
                    WHERE Email = @Email
                    AND IsDeleted = 0
                    ";

            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Users>(sql,
                new { Email = email });
        }

        public async Task CreateAsync(Users user)
        {
            var sql = @"INSERT INTO Users
                    (Id, TenantId, Email, PasswordHash, CreatedOn, IsActive, IsDeleted)
                    VALUES
                    (@Id, @TenantId, @Email, @PasswordHash, @CreatedOn, 1, 0)";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(sql, user);
        }

        public async Task<List<string>> GetUserRolesAsync(Guid userId, Guid? tenantId)
        {
            var sql = @"
        SELECT r.Name
        FROM UserRoles ur
        INNER JOIN Roles r ON ur.RoleId = r.Id
        WHERE ur.UserId = @UserId
          AND ur.IsDeleted = 0
          AND r.IsDeleted = 0
          AND (@TenantId IS NULL OR ur.TenantId = @TenantId)";
            using var connection = _context.CreateConnection();
            var roles = await connection.QueryAsync<string>(sql, new
            {
                UserId = userId,
                TenantId = tenantId
            });

            return [.. roles];
        }

        public async Task<Users?> GetByIdAsync(Guid id)
        {
            var sql = @"SELECT * FROM Users 
                WHERE Id = @Id 
                AND IsDeleted = 0";

            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<Users>(sql, new { Id = id });
        }
        public async Task<MeResponseDto?> GetProfileAsync(Guid userId, Guid? tenantId)
        {
            var sql = @"
-- USER + TENANT
SELECT 
    u.Id AS UserId,
    u.TenantId,
    t.Name AS TenantName,
    t.Code,
    u.LastLoginAt,
    ts.Name AS TenantStatus
FROM Users u
LEFT JOIN Tenants t ON u.TenantId = t.Id
LEFT JOIN TenantStatus ts ON t.StatusId = ts.Id
WHERE u.Id = @UserId AND u.IsDeleted = 0;

-- ACTIVE SUBSCRIPTION
SELECT TOP 1
    sp.Name AS PlanName,
    s.StartDate,
    s.PlanEndOn,
    s.StatusId
FROM TenantSubscriptions s
INNER JOIN SubscriptionPlans sp ON s.PlanId = sp.Id
WHERE s.TenantId = @TenantId
AND s.IsActive = 1
AND s.IsDeleted = 0;

-- ROLES + PERMISSIONS
SELECT 
    r.Name AS RoleName,
    p.Code AS PermissionCode
FROM UserRoles ur
INNER JOIN Roles r ON ur.RoleId = r.Id
LEFT JOIN RolePermissions rp ON rp.RoleId = r.Id
LEFT JOIN Permissions p ON rp.PermissionId = p.Id
WHERE ur.UserId = @UserId
AND ur.IsDeleted = 0
AND r.IsDeleted = 0;

-- TENANT VERIFICATION
SELECT TOP 1
    tv.IsVerified,
    vl.Name AS VerificationLevel,
    tv.VerifiedOn
FROM TenantVerifications tv
INNER JOIN VerificationLevels vl ON tv.VerificationLevel = vl.Id
WHERE tv.TenantId = @TenantId
AND tv.IsDeleted = 0
ORDER BY tv.CreatedOn DESC;
";

            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, new
            {
                UserId = userId,
                TenantId = tenantId
            });

            var user = await multi.ReadFirstOrDefaultAsync<MeResponseDto>();
            if (user == null) return null;

            var subscription = await multi.ReadFirstOrDefaultAsync<SubscriptionDto>();
            user.TenantSubscription = subscription;

            var rolePermissionRows = await multi.ReadAsync<dynamic>();

            var groupedRoles = rolePermissionRows
                .GroupBy(r => (string)r.RoleName)
                .Select(g => new RoleWithPermissionsDto
                {
                    RoleName = g.Key,
                    Permissions = g
                        .Where(x => x.PermissionCode != null)
                        .Select(x => (string)x.PermissionCode)
                        .Distinct()
                        .ToList()
                }).ToList();

            user.Roles = groupedRoles;

            var verification = await multi.ReadFirstOrDefaultAsync<TenantVerificationDto>();
            user.TenantVerification = verification;

            return user;
        }

        public async Task<List<string>> GetUserPermissionsAsync(Guid userId, Guid? tenantId)
        {
            var sql = @"
SELECT DISTINCT p.Code
FROM UserRoles ur
INNER JOIN RolePermissions rp ON ur.RoleId = rp.RoleId
INNER JOIN Permissions p ON rp.PermissionId = p.Id
WHERE ur.UserId = @UserId
AND ur.IsDeleted = 0
AND rp.IsDeleted = 0
AND p.IsDeleted = 0
AND (@TenantId IS NULL OR ur.TenantId = @TenantId)
";

            using var connection = _context.CreateConnection();

            var result = await connection.QueryAsync<string>(sql, new
            {
                UserId = userId,
                TenantId = tenantId
            });

            return result.ToList();
        }
        public async Task UpdateLastLoginAsync(Guid userId)
        {
            var sql = @"
        UPDATE Users
        SET LastLoginAt = GETUTCDATE(),
            ModifiedOn  = GETUTCDATE()
        WHERE Id = @UserId";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(sql, new { UserId = userId });
        }


    }
}
