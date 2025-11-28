using System.Security.Claims;
using ShefaafECommerce.Domain.Entities;

namespace ShefaafECommerce.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
        Task<RefreshToken> CreateRefreshTokenAsync(User user);
        Task<bool> ValidateRefreshTokenAsync(string token);
    }
}
