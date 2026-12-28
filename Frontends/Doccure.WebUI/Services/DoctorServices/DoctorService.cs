using Doccure.WebUI.Dtos.DoctorDtos;
using Doccure.WebUI.Infrastructure.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace Doccure.WebUI.Services.DoctorServices;

public sealed class DoctorService(HttpClient httpClient) : IDoctorService
{
    public async Task CreateDoctorAsync(CreateDoctorDto createDoctorDto)
    {
        ArgumentNullException.ThrowIfNull(createDoctorDto);

        // Backend sözleşmesindeki koleksiyon alanları null yerine boş liste alır.
        createDoctorDto.Educations ??= [];
        createDoctorDto.Experiences ??= [];
        createDoctorDto.Awards ??= [];
        createDoctorDto.Locations ??= [];
        createDoctorDto.Services ??= [];
        createDoctorDto.Specializations ??= [];

        using var content = CreateJsonContent(createDoctorDto);
        using var response = await httpClient.PostAsync("api/doctors", content);
        await response.EnsureGatewaySuccessAsync();
    }

    public async Task DeleteDoctorAsync(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var encodedId = Uri.EscapeDataString(id);
        using var response = await httpClient.DeleteAsync($"api/doctors/{encodedId}");
        await response.EnsureGatewaySuccessAsync();
    }

    public async Task<List<ResultDoctorDto>> GetAllDoctorsAsync()
    {
        using var response = await httpClient.GetAsync("api/doctors");
        await response.EnsureGatewaySuccessAsync();

        var json = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(json))
            return [];

        var records = JArray.Parse(json);
        var doctors = new List<ResultDoctorDto>(records.Count);

        foreach (var record in records.OfType<JObject>())
        {
            var doctor = record.ToObject<ResultDoctorDto>()
                ?? throw new InvalidDataException("Doctor API geçersiz doktor kaydı döndürdü.");

            // Current API contract uses doctorId. Older responses may expose id or MongoDB _id.
            doctor.DoctorId = ReadDoctorId(record) ?? doctor.DoctorId;

            if (string.IsNullOrWhiteSpace(doctor.DoctorId))
            {
                throw new InvalidDataException(
                    "Doctor API doktor kaydı döndürdü ancak doctorId/id alanı bulunamadı.");
            }

            doctors.Add(doctor);
        }

        return doctors;
    }

    private static string? ReadDoctorId(JObject record)
    {
        // Prefer the documented API field, then accept older aliases.
        foreach (var fieldName in new[] { "doctorId", "id", "_id" })
        {
            var property = record.Properties().FirstOrDefault(candidate =>
                string.Equals(candidate.Name, fieldName, StringComparison.OrdinalIgnoreCase));

            if (property is null || property.Value.Type is JTokenType.Null or JTokenType.Undefined)
                continue;

            var value = property.Value.ToString();
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }

        return null;
    }

    public async Task<GetByIdDoctorDto> GetDoctorByIdAsync(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var encodedId = Uri.EscapeDataString(id);
        using var response = await httpClient.GetAsync($"api/doctors/{encodedId}");
        await response.EnsureGatewaySuccessAsync();

        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<GetByIdDoctorDto>(json)
            ?? throw new InvalidOperationException("Doctor API boş bir yanıt döndürdü.");
    }

    public async Task UpdateDoctorAsync(UpdateDoctorDto updateDoctorDto)
    {
        ArgumentNullException.ThrowIfNull(updateDoctorDto);

        updateDoctorDto.Educations ??= [];
        updateDoctorDto.Experiences ??= [];
        updateDoctorDto.Awards ??= [];
        updateDoctorDto.Locations ??= [];
        updateDoctorDto.Services ??= [];
        updateDoctorDto.Specializations ??= [];

        using var content = CreateJsonContent(updateDoctorDto);
        using var response = await httpClient.PutAsync("api/doctors", content);
        await response.EnsureGatewaySuccessAsync();
    }

    private static StringContent CreateJsonContent<T>(T value)
    {
        var json = JsonConvert.SerializeObject(value);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }
}
