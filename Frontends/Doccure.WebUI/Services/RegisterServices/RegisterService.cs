using Doccure.WebUI.Dtos.AuthDtos;
using System.Text;
using System.Text.Json;

namespace Doccure.WebUI.Services.RegisterServices
{
    public class RegisterService(HttpClient _client) : IRegisterService
    {
        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("https://localhost:7225/api/Registers", content);

            return response.IsSuccessStatusCode;
        }
    }
}
