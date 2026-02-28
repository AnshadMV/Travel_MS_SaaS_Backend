// ================================================================
//  SubscriptionRepository.cs  — FULL REPLACEMENT
//  Path: CoreService.Infrastructure/Repositories/
// ================================================================

namespace CoreService.Infrastructure.Repositories
{
    using CoreService.Application.DTOs.SubscriptionDto;
    using CoreService.Application.Interfaces.IRepositories;
    using CoreService.Domain.Entities;
    using Dapper;
    using global::Dapper;
    using Microsoft.Data.SqlClient;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;

    public class SubscriptionRepository(IConfiguration config) : ISubscriptionRepository
    {
        private readonly string _connectionString = config.GetConnectionString("Default")!;

        // ════════════════════════════════════════════════════════
        //  PLAN METHODS
        // ════════════════════════════════════════════════════════

        // ── GET ALL PLANS ─────────────────────────────────────────
        public async Task<List<PlanListDto>> GetAllPlansAsync()
        {
            var sql = @"
                SELECT
                    sp.Id,
                    sp.Name,
                    sp.PriceMonthly,
                    sp.PriceYearly,
                    sp.MaxUsers,
                    sp.MaxLeadsPerMonth,
                    sp.MaxPackages,
                    sp.FeaturesJson, 
                    sp.DurationDays, 
                    sp.IsActive,
                    sp.CreatedOn,
                    COUNT(ts.Id) AS ActiveTenantCount
                FROM SubscriptionPlans sp
                LEFT JOIN TenantSubscriptions ts
                    ON  ts.PlanId    = sp.Id
                    AND ts.IsActive  = 1
                    AND ts.IsDeleted = 0
                WHERE sp.IsDeleted = 0
                GROUP BY
                    sp.Id, sp.Name, sp.PriceMonthly, sp.PriceYearly,
                    sp.MaxUsers, sp.MaxLeadsPerMonth, sp.MaxPackages,
                    sp.FeaturesJson, sp.DurationDays, sp.IsActive, sp.CreatedOn
                ORDER BY sp.CreatedOn DESC";

            await using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<PlanListDto>(sql);
            return result.ToList();
        }

        // ── CREATE PLAN ───────────────────────────────────────────
        public async Task<Guid> CreatePlanAsync(CreatePlanDto dto, Guid createdBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            var checkSql = @"
        SELECT COUNT(1) FROM SubscriptionPlans
        WHERE Name = @Name AND IsDeleted = 0";

            var exists = await connection.ExecuteScalarAsync<int>(checkSql, new { dto.Name });
            if (exists > 0)
                throw new ArgumentException($"A plan named '{dto.Name}' already exists");

            if (dto.DurationDays <= 0)
                throw new ArgumentException("DurationDays must be greater than 0");

            var newId = Guid.NewGuid();

            var sql = @"
        INSERT INTO SubscriptionPlans
        (
            Id, Name, PriceMonthly, PriceYearly,
            MaxUsers, MaxLeadsPerMonth, MaxPackages,
            FeaturesJson, DurationDays, IsActive, CreatedBy
        )
        VALUES
        (
            @Id, @Name, @PriceMonthly, @PriceYearly,
            @MaxUsers, @MaxLeadsPerMonth, @MaxPackages,
            @FeaturesJson, @DurationDays, 1, @CreatedBy
        )";

            await connection.ExecuteAsync(sql, new
            {
                Id = newId,
                dto.Name,
                dto.PriceMonthly,
                dto.PriceYearly,
                dto.MaxUsers,
                dto.MaxLeadsPerMonth,
                dto.MaxPackages,
                dto.FeaturesJson,
                dto.DurationDays,
                CreatedBy = createdBy
            });

            return newId;
        }


        // ── 2. UPDATE PLAN — include DurationDays in patch ────────────────
        public async Task UpdatePlanAsync(Guid planId, UpdatePlanDto dto, Guid modifiedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            // 1. Plan must exist
            var exists = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM SubscriptionPlans WHERE Id = @PlanId AND IsDeleted = 0",
                new { PlanId = planId });

            if (exists == 0)
                throw new ArgumentException("Plan not found");

            // 2. ✅ Guard: reject if absolutely nothing was sent
            bool nothingProvided =
                dto.Name == null &&
                dto.PriceMonthly == null &&
                dto.PriceYearly == null &&
                dto.MaxUsers == null &&
                dto.MaxLeadsPerMonth == null &&
                dto.MaxPackages == null &&
                dto.FeaturesJson == null &&
                dto.DurationDays == null;

            if (nothingProvided)
                throw new ArgumentException("No fields provided to update");

            // 3. ✅ Only validate fields that were ACTUALLY sent
            if (dto.DurationDays.HasValue && dto.DurationDays.Value <= 0)
                throw new ArgumentException("DurationDays must be greater than 0");

            if (dto.PriceMonthly.HasValue && dto.PriceMonthly.Value < 0)
                throw new ArgumentException("PriceMonthly cannot be negative");

            if (dto.PriceYearly.HasValue && dto.PriceYearly.Value < 0)
                throw new ArgumentException("PriceYearly cannot be negative");

            if (dto.MaxUsers.HasValue && dto.MaxUsers.Value <= 0)
                throw new ArgumentException("MaxUsers must be greater than 0");

            if (dto.Name != null && string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Name cannot be empty or whitespace");

            // 4. ✅ Only build SET clauses for fields that were actually sent
            var setClauses = new List<string>
    {
        "ModifiedOn = GETUTCDATE()",
        "ModifiedBy = @ModifiedBy"
    };

            var parameters = new DynamicParameters();
            parameters.Add("PlanId", planId);
            parameters.Add("ModifiedBy", modifiedBy);

            if (dto.Name != null) { setClauses.Add("Name = @Name"); parameters.Add("Name", dto.Name); }
            if (dto.PriceMonthly != null) { setClauses.Add("PriceMonthly = @PriceMonthly"); parameters.Add("PriceMonthly", dto.PriceMonthly); }
            if (dto.PriceYearly != null) { setClauses.Add("PriceYearly = @PriceYearly"); parameters.Add("PriceYearly", dto.PriceYearly); }
            if (dto.MaxUsers != null) { setClauses.Add("MaxUsers = @MaxUsers"); parameters.Add("MaxUsers", dto.MaxUsers); }
            if (dto.MaxLeadsPerMonth != null) { setClauses.Add("MaxLeadsPerMonth = @MaxLeadsPerMonth"); parameters.Add("MaxLeadsPerMonth", dto.MaxLeadsPerMonth); }
            if (dto.MaxPackages != null) { setClauses.Add("MaxPackages = @MaxPackages"); parameters.Add("MaxPackages", dto.MaxPackages); }
            if (dto.FeaturesJson != null) { setClauses.Add("FeaturesJson = @FeaturesJson"); parameters.Add("FeaturesJson", dto.FeaturesJson); }
            if (dto.DurationDays != null) { setClauses.Add("DurationDays = @DurationDays"); parameters.Add("DurationDays", dto.DurationDays); }

            var sql = $@"
        UPDATE SubscriptionPlans
        SET {string.Join(", ", setClauses)}
        WHERE Id = @PlanId AND IsDeleted = 0";

            await connection.ExecuteAsync(sql, parameters);
        }




// ── TOGGLE PLAN ACTIVE ────────────────────────────────────
// Real-world logic: when plan goes inactive → all tenants on
// that plan keep their current subscription until PlanEndOn,
// but new tenants cannot be assigned to this plan.
public async Task TogglePlanActiveAsync(Guid planId, Guid modifiedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            var checkSql = @"
                SELECT IsActive FROM SubscriptionPlans
                WHERE Id = @PlanId AND IsDeleted = 0";

            var current = await connection.QueryFirstOrDefaultAsync<bool?>(
                checkSql, new { PlanId = planId });

            if (current == null)
                throw new ArgumentException("Plan not found");

            var sql = @"
                UPDATE SubscriptionPlans
                SET IsActive   = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @ModifiedBy
                WHERE Id = @PlanId AND IsDeleted = 0";

            await connection.ExecuteAsync(sql, new { PlanId = planId, ModifiedBy = modifiedBy });

            // NOTE: Existing tenant subscriptions are NOT touched.
            // Tenants keep access until their PlanEndOn date.
            // The plan being inactive only prevents NEW assignments.
            // AssignSubscriptionAsync already validates IsActive = 1.
        }

        // ── SOFT DELETE PLAN ──────────────────────────────────────
        // Real-world logic:
        //   - Plan is soft deleted (IsDeleted = 1, IsActive = 0)
        //   - Tenants currently on this plan: their TenantSubscriptions
        //     remain valid until PlanEndOn — access is NOT cut immediately
        //   - After PlanEndOn passes, SubscriptionValidationMiddleware
        //     will naturally block them
        //   - Tenants.PlanId is NOT cleared so history is preserved
        public async Task SoftDeletePlanAsync(Guid planId, Guid deletedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            // Check plan exists
            var checkSql = @"
                SELECT COUNT(1) FROM SubscriptionPlans
                WHERE Id = @PlanId AND IsDeleted = 0";

            var exists = await connection.ExecuteScalarAsync<int>(
                checkSql, new { PlanId = planId });

            if (exists == 0)
                throw new ArgumentException("Plan not found");

            // Check how many tenants are actively on this plan
            var activeTenantsSql = @"
                SELECT COUNT(1)
                FROM TenantSubscriptions ts
                WHERE ts.PlanId    = @PlanId
                  AND ts.IsActive  = 1
                  AND ts.IsDeleted = 0
                  AND ts.PlanEndOn > GETUTCDATE()";

            var activeTenantCount = await connection.ExecuteScalarAsync<int>(
                activeTenantsSql, new { PlanId = planId });

            // Soft delete the plan — tenants keep access until PlanEndOn
            var sql = @"
                UPDATE SubscriptionPlans
                SET IsDeleted  = 1,
                    IsActive   = 0,
                    DeletedOn  = GETUTCDATE(),
                    DeletedBy  = @DeletedBy,
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @DeletedBy
                WHERE Id = @PlanId AND IsDeleted = 0";

            await connection.ExecuteAsync(sql, new { PlanId = planId, DeletedBy = deletedBy });

            // Return active count so service can include it in response message
            if (activeTenantCount > 0)
                throw new InvalidOperationException(
                    $"Plan deleted. {activeTenantCount} tenant(s) still have active access until their PlanEndOn date.");
        }


        // ════════════════════════════════════════════════════════
        //  TENANT SUBSCRIPTION METHODS
        // ════════════════════════════════════════════════════════

        // ── GET ALL TENANTS WITH SUBSCRIPTION DETAILS ─────────────
        public async Task<List<TenantSubscriptionResponseDto>> GetTenantsWithSubscriptionsAsync()
        {
            var sql = @"
                SELECT
                    t.Id         AS TenantId,
                    t.Name       AS TenantName,
                    t.Code       AS TenantCode,
                    t.IsActive,
                    t.IsVerified,

                    -- Subscription fields (prefixed for Dapper split)
                    ts.Id        AS Id,
                    sp.Name      AS PlanName,
                    sp.PriceMonthly,
                    sp.PriceYearly,
                    ts.StartDate,
                    ts.PlanEndOn,
                    ss.Name      AS Status,
                    ts.AutoRenew,
                    ts.IsActive  AS IsActive
                FROM Tenants t
                LEFT JOIN TenantSubscriptions ts
                    ON  ts.TenantId  = t.Id
                    AND ts.IsActive  = 1
                    AND ts.IsDeleted = 0
                LEFT JOIN SubscriptionPlans sp  ON ts.PlanId   = sp.Id
                LEFT JOIN SubscriptionStatus ss ON ts.StatusId = ss.Id
                WHERE t.IsDeleted = 0
                ORDER BY t.CreatedOn DESC";

            await using var connection = new SqlConnection(_connectionString);

            var result = await connection.QueryAsync<TenantSubscriptionResponseDto, SubscriptionDetailDto, TenantSubscriptionResponseDto>(
                sql,
                (tenant, subscription) =>
                {
                    // subscription is null when LEFT JOIN returns no match
                    if (subscription?.Id != Guid.Empty)
                        tenant.Subscription = subscription;
                    return tenant;
                },
                splitOn: "Id"
            );

            return result.ToList();
        }

        // ── ASSIGN / RENEW SUBSCRIPTION  — auto-calculate or use override ───────
        public async Task<AssignSubscriptionResponseDto> AssignSubscriptionAsync(
    Guid tenantId,
    AssignSubscriptionDto dto,
    Guid assignedBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            // Validate tenant
            var tenantExists = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM Tenants WHERE Id = @TenantId AND IsDeleted = 0",
                new { TenantId = tenantId });

            if (tenantExists == 0)
                throw new ArgumentException("Tenant not found");

            // Fetch plan — DurationDays is the source of truth
            var plan = await connection.QueryFirstOrDefaultAsync<(Guid Id, string Name, int DurationDays)>(
                @"SELECT Id, Name, DurationDays FROM SubscriptionPlans
          WHERE Id = @PlanId AND IsActive = 1 AND IsDeleted = 0",
                new { dto.PlanId });

            if (plan == default)
                throw new ArgumentException("Plan not found or inactive");

            // ✅ Always auto-calculate PlanEndOn from DurationDays
            var startDate = DateTime.UtcNow;
            var planEndOn = startDate.AddDays(plan.DurationDays);

            // Deactivate existing active subscription
            await connection.ExecuteAsync(@"
        UPDATE TenantSubscriptions
        SET IsActive   = 0,
            StatusId   = 3,         -- Expired/Superseded
            ModifiedOn = GETUTCDATE(),
            ModifiedBy = @AssignedBy
        WHERE TenantId = @TenantId
          AND IsActive  = 1
          AND IsDeleted = 0",
                new { TenantId = tenantId, AssignedBy = assignedBy });

            // Insert new subscription
            await connection.ExecuteAsync(@"
        INSERT INTO TenantSubscriptions
            (TenantId, PlanId, StartDate, PlanEndOn, StatusId, AutoRenew, IsActive, CreatedBy)
        VALUES
            (@TenantId, @PlanId, @StartDate, @PlanEndOn, 1, @AutoRenew, 1, @AssignedBy)",
                new
                {
                    TenantId = tenantId,
                    dto.PlanId,
                    StartDate = startDate,
                    PlanEndOn = planEndOn,
                    dto.AutoRenew,
                    AssignedBy = assignedBy
                });

            // Sync PlanId on Tenants table
            await connection.ExecuteAsync(@"
        UPDATE Tenants
        SET PlanId     = @PlanId,
            ModifiedOn = GETUTCDATE(),
            ModifiedBy = @AssignedBy
        WHERE Id = @TenantId",
                new { dto.PlanId, TenantId = tenantId, AssignedBy = assignedBy });

            return new AssignSubscriptionResponseDto
            {
                TenantId = tenantId,
                PlanId = dto.PlanId,
                PlanName = plan.Name,
                StartDate = startDate,
                PlanEndOn = planEndOn,
                DurationDays = plan.DurationDays,
                AutoRenew = dto.AutoRenew,
                IsActive = true
            };
        }

        // ── CANCEL SUBSCRIPTION ───────────────────────────────────
        public async Task CancelSubscriptionAsync(Guid tenantId, Guid cancelledBy)
        {
            await using var connection = new SqlConnection(_connectionString);

            var checkSql = @"
                SELECT COUNT(1) FROM TenantSubscriptions
                WHERE TenantId  = @TenantId
                  AND IsActive  = 1
                  AND IsDeleted = 0";

            var hasActive = await connection.ExecuteScalarAsync<int>(
                checkSql, new { TenantId = tenantId });

            if (hasActive == 0)
                throw new ArgumentException("No active subscription found for this tenant");

            var sql = @"
                UPDATE TenantSubscriptions
                SET IsActive   = 0,
                    StatusId   = 3,           -- Cancelled
                    ModifiedOn = GETUTCDATE(),
                    ModifiedBy = @CancelledBy
                WHERE TenantId  = @TenantId
                  AND IsActive  = 1
                  AND IsDeleted = 0";

            await connection.ExecuteAsync(sql, new
            {
                TenantId = tenantId,
                CancelledBy = cancelledBy
            });
        }
    }
}