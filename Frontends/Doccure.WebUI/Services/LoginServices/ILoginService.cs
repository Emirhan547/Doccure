using Doccure.WebUI.Dtos.LoginDtos;
using Doccure.WebUI.Dtos.TokenDtos;

namespace Doccure.WebUI.Services.LoginServices;

public interface ILoginService
{
    Task<TokenResponseDto?> LoginAsync(
        LoginDto loginDto,
        CancellationToken cancellationToken = default);

    Task RevokeRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default);
}
