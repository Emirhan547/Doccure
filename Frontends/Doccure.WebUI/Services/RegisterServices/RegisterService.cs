using System.Net.Http.Json;
using Doccure.WebUI.Dtos.AuthDtos;

namespace Doccure.WebUI.Services.RegisterServices;

public sealed class RegisterService(HttpClient httpClient) : IRegisterService
{
    public async Task<bool> RegisterAsync(
        RegisterDto dto,
        CancellationToken cancellationToken = default)
    {
        // This payload intentionally matches IdentityService.RegisterDto.
        var request = new
        {
            dto.Name,
            dto.Surname,
            dto.Username,
            dto.Email,
            dto.Password,
            dto.City
        };

        using var response = await httpClient.PostAsJsonAsync(
            "api/registers",
            request,
            cancellationToken);

        return response.IsSuccessStatusCode;
    }
}
