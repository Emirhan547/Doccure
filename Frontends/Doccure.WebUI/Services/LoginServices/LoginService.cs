using System.Net;
using System.Net.Http.Json;
using Doccure.WebUI.Dtos.LoginDtos;
using Doccure.WebUI.Dtos.TokenDtos;

namespace Doccure.WebUI.Services.LoginServices;

public sealed class LoginService(HttpClient httpClient) : ILoginService
{
    public async Task<TokenResponseDto?> LoginAsync(
        LoginDto loginDto,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "api/logins",
            loginDto,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponseDto>(
            cancellationToken: cancellationToken);

        if (tokenResponse is null ||
            string.IsNullOrWhiteSpace(tokenResponse.AccessToken) ||
            string.IsNullOrWhiteSpace(tokenResponse.RefreshToken))
        {
            throw new InvalidDataException(
                "Login API did not return a valid access/refresh token pair.");
        }

        return tokenResponse;
    }

    public async Task RevokeRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return;
        }

        using var response = await httpClient.PostAsJsonAsync(
            "api/logins/revoke",
            new { RefreshToken = refreshToken },
            cancellationToken);

        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized)
        {
            return;
        }

        response.EnsureSuccessStatusCode();
    }
}
