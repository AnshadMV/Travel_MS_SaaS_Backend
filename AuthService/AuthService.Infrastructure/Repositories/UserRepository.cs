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
    public class UserRepository : IUserRepository
    {
        private readonly DapperContext _context;

        public UserRepository(DapperContext context)
        {
            _context = context;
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

    }
}
