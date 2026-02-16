using AuthService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IRepositories
{
    public interface IUserRepository
    {
        Task<Users?> GetByEmailAsync( string email);
        Task CreateAsync(Users user);
        Task<List<string>> GetUserRolesAsync(Guid userId, Guid? tenantId);

    }

}
