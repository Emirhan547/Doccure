using Doccure.IdentityService.Dtos;

namespace Doccure.IdentityService.Services.AuthServices
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterDto dto);
        Task<bool?> LoginAsync(LoginDto dto);
    }
}
