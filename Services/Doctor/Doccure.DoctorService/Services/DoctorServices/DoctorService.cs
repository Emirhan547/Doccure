
using Doccure.DoctorService.Dtos.BranchDtos;
using Doccure.DoctorService.Dtos.DoctorDtos;
using Doccure.DoctorService.Entities;
using Doccure.DoctorService.Settings;
using Mapster;
using MongoDB.Driver;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Doccure.DoctorService.Services.DoctorServices
{
    public class DoctorService : IDoctorService
    {
        private readonly IMongoCollection<Doctor> _doctorCollection;

        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DoctorService(IDatabaseSettings _settings,HttpClient httpClient,IHttpContextAccessor httpContextAccessor)
        {
            var client = new MongoClient(_settings.ConnectionString);
            var database = client.GetDatabase(_settings.DatabaseName);
            _doctorCollection = database.GetCollection<Doctor>(_settings.DoctorCollectionName);
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task CreateAsync(CreateDoctorDto dto)
        {
            var entity = dto.Adapt<Doctor>();
            await _doctorCollection.InsertOneAsync(entity);
        }
        public async Task DeleteAsync(string id)
        {
            await _doctorCollection.DeleteOneAsync(x => x.Id == id);
        }
        public async Task<List<ResultDoctorDto>> GetAllAsync()
        {
            var values = await _doctorCollection.Find(x => true).ToListAsync();
            return values.Adapt<List<ResultDoctorDto>>();
        }
        public async Task<GetByIdDoctorDto> GetByIdAsync(string id)
        {
            var value = await _doctorCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return value.Adapt<GetByIdDoctorDto>();
        }

        public async Task<GetDoctorNameAndSurnameByIdDto?> GetDoctorByIdAsync(string id)
        {
            var value = await _doctorCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (value is null)
            {
                return null;
            }

            using var request = new HttpRequestMessage(HttpMethod.Get,$"api/branches/{value.BranchId}");

            var authorizationHeader = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
            if (!string.IsNullOrWhiteSpace(authorizationHeader) &&
                AuthenticationHeaderValue.TryParse(authorizationHeader, out var authorization))
            {
                request.Headers.Authorization = authorization;
            }

            using var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var branch = await response.Content.ReadFromJsonAsync<BranchDto>();

            return new GetDoctorNameAndSurnameByIdDto
            {
                DoctorId = value.Id,
                Name = value.Name,
                Surname = value.Surname,
                BranchId = value.BranchId,
                BranchName = branch?.BranchName ?? string.Empty
            };
        }

        public async Task UpdateAsync(UpdateDoctorDto dto)
        {
            var entity = dto.Adapt<Doctor>();
            await _doctorCollection.ReplaceOneAsync(x => x.Id == dto.Id, entity);
        }
    }
}
