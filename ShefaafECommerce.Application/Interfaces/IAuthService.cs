using ShefaafECommerce.Application.DTOs.Auth;

namespace ShefaafECommerce.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
        Task<bool> RevokeTokenAsync(string token);
        Task<bool> LogoutAsync(Guid userId);
    }
}
