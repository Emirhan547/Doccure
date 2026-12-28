using Doccure.WebUI.Dtos.AuthDtos;

namespace Doccure.WebUI.Services.RegisterServices;

public interface IRegisterService
{
    Task<bool> RegisterAsync(
        RegisterDto dto,
        CancellationToken cancellationToken = default);
}
