using AuthService.Application.DTOs.TenantDto;
using AuthService.Application.Interfaces.IRepositories;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Infrastructure.Repositories
{
    public class TenantRepository(IConfiguration config) : ITenantRepository
    {
        private readonly string _connectionString = config.GetConnectionString("Default")!;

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

    }

}
