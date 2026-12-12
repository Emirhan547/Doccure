using Doccure.IdentityService.Dtos;

namespace Doccure.IdentityService.Services.AuthServices
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterDto dto);
        Task<AuthTokenResponseDto?> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);
        Task<AuthTokenResponseDto?> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
        Task<bool> RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    }
}
