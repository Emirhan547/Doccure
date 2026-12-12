using Doccure.WebUI.Dtos.PharmacyDtos;
using Newtonsoft.Json;
using System.Text;

namespace Doccure.WebUI.Services.MedicineServices
{
    public class MedicineService(HttpClient _httpClient) : IMedicineService
    {
        public async Task CreateMedicineAsync(CreateMedicineDto createMedicineDto)
        {
            var jsonData = JsonConvert.SerializeObject(createMedicineDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await _httpClient.PostAsync("https://localhost:7294/api/Medicines", stringContent);
        }
        public async Task DeleteMedicineAsync(string id)
        {
            var responseMessage = await _httpClient.DeleteAsync($"https://localhost:5000/api/Medicinees?id={id}");
        }
        public async Task<List<ResultMedicineDto>> GetAllMedicinesAsync()
        {
            var responseMessage = await _httpClient.GetAsync("https://localhost:7294/api/Medicines");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultMedicineDto>>(jsonData);
            return values;
        }

        public async Task<GetByIdMedicineDto> GetMedicineByIdAsync(string id)
        {
            var responseMessage = await _httpClient.GetAsync($"https://localhost:5000/api/Medicinees/GetMedicine?id={id}");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<GetByIdMedicineDto>(jsonData);
            return values;
        }
        public async Task UpdateMedicineAsync(UpdateMedicineDto dto)
        {
            var jsonData = JsonConvert.SerializeObject(dto); StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await _httpClient.PutAsync("https://localhost:5000/api/Medicinees", stringContent);
        }
    }
}
