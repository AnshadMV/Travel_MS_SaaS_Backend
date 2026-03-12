using CoreService.Application.DTOs.TenantDto;
using CoreService.Application.Interfaces.IRepositories;
using CoreService.Application.Interfaces.IServices;
using CoreService.Domain.Entities;
using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreService.Infrastructure.Repositories
{
    public class TenantRepository(IConfiguration config, IRedisCacheService cache) : ITenantRepository
    {
        private readonly string _connectionString = config.GetConnectionString("Default")!;
        private readonly IRedisCacheService _cache = cache;
        public async Task RegisterTenantAsync(RegisterTenantDto dto, Guid platformUserId)
        {
            await using var connection = new SqlConnection(_connectionString);

            var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            await connection.ExecuteAsync(
                "sp_RegisterTenant",
                new
                {
                    dto.Name,
                    dto.Code,
                    dto.PlanId,
                    dto.AdminEmail,
                    PasswordHash = hash,
                    PlatformUserId = platformUserId
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task VerifyTenantAsync( Guid tenantId,VerifyTenantDto dto,Guid verifiedByUserId)
        {
            await using var connection = new SqlConnection(_connectionString);

            await connection.ExecuteAsync(
                "sp_VerifyTenant",
                new
                {
                    TenantId = tenantId,
                    dto.Email,
                    dto.PhoneNumber,
                    dto.DocumentUrl,
                    dto.DocumentType,
                    dto.DocumentExpiry,
                    dto.VerificationText,
                    dto.VerificationLevel,
                    VerifiedBy = verifiedByUserId
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<List<TenantListDto>> GetAllTenantsAsync()
        {
            var sql = @"
        -- 1. All tenants
        SELECT
            t.Id,
            t.Name,
            t.Code,
            ts.Name      AS Status,
            t.IsActive,
            t.IsVerified,
            t.CreatedOn,
            t.LastLoginAt,
            cb.Email     AS CreatedByEmail
        FROM Tenants t
        INNER JOIN TenantStatus ts  ON t.StatusId  = ts.Id
        LEFT  JOIN Users cb         ON t.CreatedBy = cb.Id
        WHERE t.IsDeleted = 0
        ORDER BY t.CreatedOn DESC;

        -- 2. Active subscriptions
        SELECT
            s.TenantId,
            sp.Name      AS PlanName,
            s.StartDate,
            s.PlanEndOn,
            ss.Name      AS Status,
            s.AutoRenew
        FROM TenantSubscriptions s
        INNER JOIN SubscriptionPlans  sp ON s.PlanId   = sp.Id
        INNER JOIN SubscriptionStatus ss ON s.StatusId = ss.Id
        WHERE s.IsActive  = 1
          AND s.IsDeleted = 0;

        -- 3. Verification details  ← ALL JOINs are LEFT JOIN now
        SELECT
            tv.TenantId,
            tv.IsVerified,
            vl.Name      AS VerificationLevel,
            tv.VerifiedOn,
            vb.Email     AS VerifiedByEmail
        FROM TenantVerifications tv
        LEFT JOIN VerificationLevels vl ON tv.VerificationLevel = vl.Id
        LEFT JOIN Users vb              ON tv.VerifiedBy        = vb.Id
        WHERE tv.IsDeleted = 0;

        -- 4. All users with roles per tenant
        SELECT
            u.TenantId,
            u.Id         AS UserId,
            u.Email,
            u.IsActive,
            r.Name       AS RoleName,
            p.Code       AS PermissionCode
        FROM Users u
        INNER JOIN UserRoles ur       ON ur.UserId      = u.Id
        INNER JOIN Roles r            ON ur.RoleId      = r.Id
        LEFT  JOIN RolePermissions rp ON rp.RoleId      = r.Id
        LEFT  JOIN Permissions p      ON rp.PermissionId = p.Id
        WHERE u.IsDeleted  = 0
          AND ur.IsDeleted = 0
          AND r.IsDeleted  = 0;";

            await using var connection = new SqlConnection(_connectionString);
            using var multi = await connection.QueryMultipleAsync(sql);

            var tenants = (await multi.ReadAsync<TenantListDto>()).ToList();
            var subscriptions = (await multi.ReadAsync<dynamic>()).ToList();
            var verifications = (await multi.ReadAsync<dynamic>()).ToList();
            var userRows = (await multi.ReadAsync<dynamic>()).ToList();

            // Map subscriptions
            var subDict = subscriptions
                .GroupBy(s => (Guid)s.TenantId)
                .ToDictionary(g => g.Key, g =>
                {
                    var s = g.First();
                    return new TenantSubscriptionSummaryDto
                    {
                        PlanName = s.PlanName,
                        StartDate = s.StartDate,
                        PlanEndOn = s.PlanEndOn,
                        Status = s.Status,
                        AutoRenew = s.AutoRenew
                    };
                });

            // Map verifications
            var verDict = verifications
                .GroupBy(v => (Guid)v.TenantId)
                .ToDictionary(g => g.Key, g =>
                {
                    var v = g.First();
                    return new TenantVerificationSummaryDto
                    {
                        IsVerified = v.IsVerified,
                        VerificationLevel = v.VerificationLevel,  // null-safe — LEFT JOIN
                        VerifiedOn = v.VerifiedOn,
                        VerifiedByEmail = v.VerifiedByEmail
                    };
                });

            // Map users + roles + permissions
            var userDict = userRows
                    .Where(r => r.TenantId != null)
                .GroupBy(r => (Guid)r.TenantId)
                .ToDictionary(g => g.Key, g =>
                    g.GroupBy(r => (Guid)r.UserId)
                     .Select(ug =>
                     {
                         var first = ug.First();
                         return new TenantUserSummaryDto
                         {
                             UserId = (Guid)first.UserId,
                             Email = (string)first.Email,
                             IsActive = (bool)first.IsActive,
                             RoleName = (string)first.RoleName,
                             Permissions = ug
                                 .Where(x => x.PermissionCode != null)
                                 .Select(x => (string)x.PermissionCode)
                                 .Distinct()
                                 .ToList()
                         };
                     }).ToList()
                );

            foreach (var tenant in tenants)
            {
                tenant.Subscription = subDict.GetValueOrDefault(tenant.Id);
                tenant.Verification = verDict.GetValueOrDefault(tenant.Id);
                tenant.Users = userDict.GetValueOrDefault(tenant.Id) ?? new();
            }

            return tenants;
        }

        public async Task<TenantDetailDto?> GetTenantByIdAsync(Guid tenantId)
        {
            var sql = @"
        -- 1. Tenant
        SELECT
            t.Id,
            t.Name,
            t.Code,
            ts.Name      AS Status,
            t.IsActive,
            t.IsVerified,
            t.CreatedOn,
            t.LastLoginAt,
            cb.Email     AS CreatedByEmail
        FROM Tenants t
        INNER JOIN TenantStatus ts  ON t.StatusId = ts.Id
        LEFT  JOIN Users cb         ON t.CreatedBy = cb.Id
        WHERE t.Id = @TenantId AND t.IsDeleted = 0;

        -- 2. Active subscription
        SELECT TOP 1
            sp.Name      AS PlanName,
            s.StartDate,
            s.PlanEndOn,
            ss.Name      AS Status,
            s.AutoRenew
        FROM TenantSubscriptions s
        INNER JOIN SubscriptionPlans  sp ON s.PlanId   = sp.Id
        INNER JOIN SubscriptionStatus ss ON s.StatusId = ss.Id
        WHERE s.TenantId  = @TenantId
          AND s.IsActive  = 1
          AND s.IsDeleted = 0
        ORDER BY s.PlanEndOn DESC;

        -- 3. Verification
        SELECT TOP 1
            tv.IsVerified,
            vl.Name      AS VerificationLevel,
            tv.VerifiedOn,
            vb.Email     AS VerifiedByEmail
        FROM TenantVerifications tv
        INNER JOIN VerificationLevels vl ON tv.VerificationLevel = vl.Id
        LEFT  JOIN Users vb              ON tv.VerifiedBy        = vb.Id
        WHERE tv.TenantId  = @TenantId
          AND tv.IsDeleted = 0
        ORDER BY tv.CreatedOn DESC;

        -- 4. Users with roles + permissions
        SELECT
            u.Id         AS UserId,
            u.Email,
            u.IsActive,
            r.Name       AS RoleName,
            p.Code       AS PermissionCode
        FROM Users u
        INNER JOIN UserRoles ur       ON ur.UserId       = u.Id
        INNER JOIN Roles r            ON ur.RoleId       = r.Id
        LEFT  JOIN RolePermissions rp ON rp.RoleId       = r.Id
        LEFT  JOIN Permissions p      ON rp.PermissionId = p.Id
        WHERE u.TenantId   = @TenantId
          AND u.IsDeleted  = 0
          AND ur.IsDeleted = 0
          AND r.IsDeleted  = 0
AND u.TenantId IS NOT NULL;";

            await using var connection = new SqlConnection(_connectionString);
            using var multi = await connection.QueryMultipleAsync(sql, new { TenantId = tenantId });

            var tenant = await multi.ReadFirstOrDefaultAsync<TenantDetailDto>();
            if (tenant == null) return null;

            tenant.Subscription = await multi.ReadFirstOrDefaultAsync<TenantSubscriptionSummaryDto>();
            tenant.Verification = await multi.ReadFirstOrDefaultAsync<TenantVerificationSummaryDto>();

            var userRows = (await multi.ReadAsync<dynamic>()).ToList();

            tenant.Users = userRows
                .GroupBy(r => (Guid)r.UserId)
                .Select(ug =>
                {
                    var first = ug.First();
                    return new TenantUserSummaryDto
                    {
                        UserId = (Guid)first.UserId,
                        Email = (string)first.Email,
                        IsActive = (bool)first.IsActive,
                        RoleName = (string)first.RoleName,
                        Permissions = ug
                            .Where(x => x.PermissionCode != null)
                            .Select(x => (string)x.PermissionCode)
                            .Distinct()
                            .ToList()
                    };
                }).ToList();

            return tenant;
        }
        public async Task ToggleTenantActiveAsync(Guid tenantId, Guid performedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            // ── Step 1: Check tenant exists first ────────────────────────
            var checkSql = @"
        SELECT IsActive FROM Tenants
        WHERE Id = @TenantId AND IsDeleted = 0";

            var currentIsActive = await connection.QueryFirstOrDefaultAsync<bool?>(
                checkSql, new { TenantId = tenantId });

            if (currentIsActive == null)
                throw new ArgumentException("Tenant not found");
            var newIsActive = currentIsActive == true ? 0 : 1;
            var newStatusId = newIsActive == 1 ? 1 : 2;  // 1=Active, 2=Suspended

            // ── Step 2: Toggle — separate plain ExecuteAsync ─────────────
            var updateSql = @"
        -- Toggle the tenant itself
        UPDATE Tenants
        SET IsActive   = @NewIsActive,
            StatusId   = @NewStatusId,
            ModifiedOn = GETUTCDATE(),
            ModifiedBy = @PerformedBy
        WHERE Id        = @TenantId
          AND IsDeleted = 0;

        -- Cascade: toggle ALL users under this tenant
        UPDATE Users
        SET IsActive   = @NewIsActive,
            ModifiedOn = GETUTCDATE(),
            ModifiedBy = @PerformedBy
        WHERE TenantId  = @TenantId
          AND IsDeleted = 0;";

            await connection.ExecuteAsync(updateSql, new
            {
                TenantId = tenantId,
                PerformedBy = performedBy,
                NewIsActive = newIsActive,
                NewStatusId = newStatusId
            });
            await _cache.RemoveAsync($"tenant:status:{tenantId}");

        }

        public async Task ChangeTenantStatusAsync(Guid tenantId, byte statusId, Guid performedBy)
        {
            // Validate StatusId exists
            var checkSql = @"
        SELECT COUNT(1) FROM TenantStatus WHERE Id = @StatusId";

            await using var connection = new SqlConnection(_connectionString);
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, new { StatusId = statusId });

            if (exists == 0)
                throw new ArgumentException($"Invalid StatusId: {statusId}");

            var sql = @"
        UPDATE Tenants
        SET StatusId   = @StatusId,
            -- if setting to Suspended or Inactive, also deactivate
            IsActive   = CASE WHEN @StatusId = 1 THEN 1 ELSE 0 END,
            ModifiedOn = GETUTCDATE(),
            ModifiedBy = @PerformedBy
        WHERE Id        = @TenantId
          AND IsDeleted = 0";

            var rows = await connection.ExecuteAsync(sql, new
            {
                TenantId = tenantId,
                StatusId = statusId,
                PerformedBy = performedBy
            });

            if (rows == 0)
                throw new ArgumentException("Tenant not found");
            await _cache.RemoveAsync($"tenant:status:{tenantId}");

        }
        public async Task SoftDeleteTenantAsync(Guid tenantId, Guid performedBy)
        {
            // Soft delete tenant + its users + active subscriptions in one transaction
            var sql = @"
        BEGIN TRANSACTION;

        -- Soft delete tenant
        UPDATE Tenants
        SET IsDeleted  = 1,
            IsActive   = 0,
            DeletedOn  = GETUTCDATE(),
            DeletedBy  = @PerformedBy,
            ModifiedOn = GETUTCDATE(),
            ModifiedBy = @PerformedBy
        WHERE Id        = @TenantId
          AND IsDeleted = 0;

        -- Soft delete all users under this tenant
        UPDATE Users
        SET IsDeleted  = 1,
            IsActive   = 0,
            DeletedOn  = GETUTCDATE(),
            DeletedBy  = @PerformedBy,
            ModifiedOn = GETUTCDATE(),
            ModifiedBy = @PerformedBy
        WHERE TenantId  = @TenantId
          AND IsDeleted = 0;

        -- Deactivate subscriptions
        UPDATE TenantSubscriptions
        SET IsActive   = 0,
            StatusId   = 3,           -- Cancelled
            IsDeleted  = 1,
            DeletedOn  = GETUTCDATE(),
            DeletedBy  = @PerformedBy,
            ModifiedOn = GETUTCDATE(),
            ModifiedBy = @PerformedBy
        WHERE TenantId  = @TenantId
          AND IsDeleted = 0;

        COMMIT TRANSACTION;";

            await using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(sql, new { TenantId = tenantId, PerformedBy = performedBy });
        }
        public async Task<TenantStatusDto?> GetTenantStatusAsync(Guid tenantId)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<TenantStatusDto>(@"
        SELECT IsActive, IsDeleted, IsVerified
        FROM Tenants
        WHERE Id = @TenantId",
                new { TenantId = tenantId });
        }

    }

}
