using AuthService.Application.Interfaces.IRepositories;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace AuthService.Infrastructure.Repositories
{
    public class OtpRepository(IConfiguration config) : IOtpRepository
    {
        private readonly string _connectionString = config.GetConnectionString("Default")!;

        // ── SAVE OTP ──────────────────────────────────────────────
        public async Task SaveOtpAsync(
            Guid userId, string code, byte purposeId, DateTime expiresOn)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "sp_SendOtp",
                new { UserId = userId, Code = code, PurposeId = purposeId, ExpiresOn = expiresOn },
                commandType: CommandType.StoredProcedure);
        }

        // ── VERIFY EMAIL OTP ──────────────────────────────────────
        public async Task VerifyEmailOtpAsync(Guid userId, Guid tenantId, string code)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "sp_VerifyEmailOtp",
                new { UserId = userId, TenantId = tenantId, Code = code },
                commandType: CommandType.StoredProcedure);
        }

        // ── GET USER EMAIL ────────────────────────────────────────
        public async Task<string?> GetUserEmailAsync(Guid userId)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<string>(@"
                SELECT Email FROM Users
                WHERE Id        = @UserId
                  AND IsDeleted = 0",
                new { UserId = userId });
        }

        // ── GET TENANTADMIN (for platform-triggered OTP) ──────────
        public async Task<(Guid UserId, string Email)?> GetTenantAdminAsync(Guid tenantId)
        {
            await using var connection = new SqlConnection(_connectionString);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(@"
                SELECT u.Id    AS UserId,
                       u.Email AS Email
                FROM Users u
                INNER JOIN UserRoles ur ON ur.UserId   = u.Id
                INNER JOIN Roles r      ON r.Id        = ur.RoleId
                WHERE r.TenantId   = @TenantId
                  AND r.Name       = 'TenantAdmin'
                  AND u.IsDeleted  = 0
                  AND r.IsDeleted  = 0
                  AND ur.IsDeleted = 0",
                new { TenantId = tenantId });

            if (result == null) return null;
            return ((Guid)result.UserId, (string)result.Email);
        }
    }
}