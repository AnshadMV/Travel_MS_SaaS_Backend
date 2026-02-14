using Dapper;
using BCrypt.Net;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace AuthService.Infrastructure.Data;

public class DbSeeder(IConfiguration config)
{

    // Dependency injection new way - c# 12 - primary constructor implementation
    private readonly IConfiguration _config = config;

    private IDbConnection CreateConnection()
        => new SqlConnection(_config.GetConnectionString("Default"));

    public async Task SeedAsync()
    {
        using var connection = CreateConnection();

        // 🔹 1️⃣ Seed Platform Super Admin
        var adminExists = await connection.ExecuteScalarAsync<int>(
            @"SELECT COUNT(1) FROM Users 
          WHERE TenantId IS NULL AND IsDeleted = 0");

        if (adminExists == 0)
        {
            await connection.ExecuteAsync(@"
            INSERT INTO Users
            (Id, TenantId, Email, PasswordHash, CreatedOn, IsActive, IsDeleted)
            VALUES
            (@Id, NULL, @Email, @PasswordHash, GETUTCDATE(), 1, 0)",
                new
                {
                    Id = Guid.NewGuid(),
                    Email = "superadmin@tms.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("SuperAdmin@123")
                });
        }

        // 🔹 2️⃣ Seed Default Tenant
        var tenant = await connection.QueryFirstOrDefaultAsync<Guid?>(
            @"SELECT Id FROM Tenants WHERE Code = @Code",
            new { Code = "BRDG_TRAVEL" });

        Guid tenantId;

        if (tenant == null)
        {
            tenantId = Guid.NewGuid();

            await connection.ExecuteAsync(@"
INSERT INTO Tenants
(Id, Name, Code, StatusId, CreatedOn, IsActive, IsDeleted)
VALUES
(@Id, @Name, @Code, @StatusId, GETUTCDATE(), 1, 0)",
    new
    {
        Id = tenantId,
        Name = "Bridgeon Travel Agency",
        Code = "BRDG_TRAVEL",
        StatusId = 1 // Active
    });

        }
        else
        {
            tenantId = tenant.Value;
        }

        var tenantAdminExists = await connection.ExecuteScalarAsync<int>(
            @"SELECT COUNT(1) FROM Users 
          WHERE TenantId = @TenantId 
          AND Email = @Email",
            new { TenantId = tenantId, Email = "admin@bridgeon.com" });

        if (tenantAdminExists == 0)
        {
            await connection.ExecuteAsync(@"
            INSERT INTO Users
            (Id, TenantId, Email, PasswordHash, CreatedOn, IsActive, IsDeleted)
            VALUES
            (@Id, @TenantId, @Email, @PasswordHash, GETUTCDATE(), 1, 0)",
                new
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId,
                    Email = "admin@bridgeon.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("TenantAdmin@123")
                });
        }
    }

}
