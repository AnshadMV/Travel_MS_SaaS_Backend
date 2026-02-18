using AuthService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.Interfaces.IRepositories
{
    public interface IRefreshTokenRepository
    {
        Task CreateAsync(RefreshTokens token);

        Task<Guid> ValidateAndRevokeAsync(string refreshToken);

        Task LogoutAsync(string refreshToken);
    }


}
