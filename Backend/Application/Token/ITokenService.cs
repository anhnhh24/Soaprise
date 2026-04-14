
using Domain.Models;
using System.Security.Claims;

namespace Application.Token
{
    public interface ITokenService
    {
        Task<ClaimsPrincipal?> ValidateToken(string token);
        Task<string> CreateAccessTokenAsync(User user);
        Task<string> CreateRefreshTokenAsync(User user);
    }
}
