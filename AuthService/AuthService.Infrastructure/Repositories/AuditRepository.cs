using AuthService.Application.DTOs.AuditDto;
using AuthService.Application.Interfaces.IRepositories;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace AuthService.Infrastructure.Repositories
{
    public class AuditRepository(IConfiguration config) : IAuditRepository
    {
        private readonly string _connectionString = config.GetConnectionString("Default")!;

        // ── WRITE GLOBAL AUDIT ────────────────────────────────────
        public async Task WriteGlobalAuditAsync(WriteAuditLogDto dto)
        {
            var sql = @"
                INSERT INTO GlobalAuditLogs
                    (TenantId, UserId, ServiceName, EntityName, EntityId,
                     ActionId, BeforeJson, AfterJson, CreatedBy)
                VALUES
                    (@TenantId, @UserId, @ServiceName, @EntityName, @EntityId,
                     @ActionId, @BeforeJson, @AfterJson, @UserId)";

            await using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(sql, new
            {
                dto.TenantId,
                dto.UserId,
                dto.ServiceName,
                dto.EntityName,
                dto.EntityId,
                dto.ActionId,
                BeforeJson = dto.Before == null ? null : JsonSerializer.Serialize(dto.Before),
                AfterJson = dto.After == null ? null : JsonSerializer.Serialize(dto.After)
            });
        }

        // ── WRITE LOGIN AUDIT ─────────────────────────────────────
        public async Task WriteLoginAuditAsync(WriteLoginAuditDto dto)
        {
            var sql = @"
                INSERT INTO LoginAuditLogs
                    (UserId, TenantId, IpAddress, DeviceInfo, Status, CreatedBy)
                VALUES
                    (@UserId, @TenantId, @IpAddress, @DeviceInfo, @Status, @UserId)";

            await using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(sql, new
            {
                dto.UserId,
                dto.TenantId,
                dto.IpAddress,
                dto.DeviceInfo,
                dto.Status
            });
        }

        // ── READ GLOBAL AUDIT LOGS ────────────────────────────────
        public async Task<PagedResult<GlobalAuditLogDto>> GetGlobalAuditLogsAsync(
            GlobalAuditFilterDto filter)
        {
            var where = new List<string> { "g.IsDeleted = 0" };

            if (filter.TenantId.HasValue)
                where.Add("g.TenantId = @TenantId");
            if (filter.UserId.HasValue)
                where.Add("g.UserId = @UserId");
            if (!string.IsNullOrEmpty(filter.EntityName))
                where.Add("g.EntityName = @EntityName");
            if (!string.IsNullOrEmpty(filter.ActionName))
                where.Add("aa.Name = @ActionName");
            if (!string.IsNullOrEmpty(filter.ServiceName))
                where.Add("g.ServiceName = @ServiceName");
            if (filter.From.HasValue)
                where.Add("g.CreatedOn >= @From");
            if (filter.To.HasValue)
                where.Add("g.CreatedOn <= @To");

            var whereClause = string.Join(" AND ", where);
            var offset = (filter.Page - 1) * filter.PageSize;

            var sql = $@"
                SELECT COUNT(1)
                FROM GlobalAuditLogs g
                INNER JOIN AuditActions aa ON aa.Id = g.ActionId
                WHERE {whereClause};

                SELECT
                    g.Id,
                    g.TenantId,
                    t.Name          AS TenantName,
                    g.UserId,
                    u.Email         AS UserEmail,
                    g.ServiceName,
                    g.EntityName,
                    g.EntityId,
                    aa.Name         AS ActionName,
                    g.BeforeJson,
                    g.AfterJson,
                    g.CreatedOn
                FROM GlobalAuditLogs g
                INNER JOIN AuditActions aa ON aa.Id    = g.ActionId
                INNER JOIN Users u         ON u.Id     = g.UserId
                LEFT  JOIN Tenants t       ON t.Id     = g.TenantId
                WHERE {whereClause}
                ORDER BY g.CreatedOn DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            await using var connection = new SqlConnection(_connectionString);

            using var multi = await connection.QueryMultipleAsync(sql, new
            {
                filter.TenantId,
                filter.UserId,
                filter.EntityName,
                ActionName = filter.ActionName,
                filter.ServiceName,
                filter.From,
                filter.To,
                Offset = offset,
                filter.PageSize
            });

            var totalCount = await multi.ReadFirstAsync<int>();
            var items = (await multi.ReadAsync<GlobalAuditLogDto>()).ToList();

            return new PagedResult<GlobalAuditLogDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        // ── READ LOGIN AUDIT LOGS ─────────────────────────────────
        public async Task<PagedResult<LoginAuditLogDto>> GetLoginAuditLogsAsync(
            LoginAuditFilterDto filter)
        {
            var where = new List<string> { "1=1" };

            if (filter.UserId.HasValue)
                where.Add("l.UserId = @UserId");
            if (filter.TenantId.HasValue)
                where.Add("l.TenantId = @TenantId");
            if (!string.IsNullOrEmpty(filter.Status))
                where.Add("l.Status = @Status");
            if (filter.From.HasValue)
                where.Add("l.CreatedOn >= @From");
            if (filter.To.HasValue)
                where.Add("l.CreatedOn <= @To");

            var whereClause = string.Join(" AND ", where);
            var offset = (filter.Page - 1) * filter.PageSize;

            var sql = $@"
                SELECT COUNT(1)
                FROM LoginAuditLogs l
                WHERE {whereClause};

                SELECT
                    l.Id,
                    l.UserId,
                    u.Email         AS Email,
                    l.TenantId,
                    t.Name          AS TenantName,
                    l.IpAddress,
                    l.DeviceInfo,
                    l.Status,
                    l.CreatedOn
                FROM LoginAuditLogs l
                INNER JOIN Users u   ON u.Id = l.UserId
                LEFT  JOIN Tenants t ON t.Id = l.TenantId
                WHERE {whereClause}
                ORDER BY l.CreatedOn DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            await using var connection = new SqlConnection(_connectionString);

            using var multi = await connection.QueryMultipleAsync(sql, new
            {
                filter.UserId,
                filter.TenantId,
                filter.Status,
                filter.From,
                filter.To,
                Offset = offset,
                filter.PageSize
            });

            var totalCount = await multi.ReadFirstAsync<int>();
            var items = (await multi.ReadAsync<LoginAuditLogDto>()).ToList();

            return new PagedResult<LoginAuditLogDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }
    }
}