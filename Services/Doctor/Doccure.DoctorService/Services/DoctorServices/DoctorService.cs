
using Doccure.DoctorService.Dtos.BranchDtos;
using Doccure.DoctorService.Dtos.DoctorDtos;
using Doccure.DoctorService.Entities;
using Doccure.DoctorService.Settings;
using Doccure.Caching;
using Microsoft.Extensions.Configuration;
using Mapster;
using MongoDB.Driver;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.RegularExpressions;

namespace Doccure.DoctorService.Services.DoctorServices
{
    public class DoctorService : IDoctorService
    {
        private const string AllDoctorsCacheKey = "doctors:all:v2";
        private readonly IMongoCollection<Doctor> _doctorCollection;

        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDoccureCache _cache;
        private readonly TimeSpan _cacheTtl;

        public DoctorService(
            IDatabaseSettings _settings,
            IMongoClient mongoClient,
            HttpClient httpClient,
            IHttpContextAccessor httpContextAccessor,
            IDoccureCache cache,
            IConfiguration configuration)
        {
            var database = mongoClient.GetDatabase(_settings.DatabaseName);
            _doctorCollection = database.GetCollection<Doctor>(_settings.DoctorCollectionName);
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _cache = cache;
            _cacheTtl = TimeSpan.FromMinutes(
                Math.Clamp(configuration.GetValue("CacheSettings:DefaultTtlMinutes", 5), 1, 60));
        }

        public async Task CreateAsync(CreateDoctorDto dto)
        {
            var entity = dto.Adapt<Doctor>();
            await _doctorCollection.InsertOneAsync(entity);
            await _cache.RemoveAsync(AllDoctorsCacheKey);
        }
        public async Task DeleteAsync(string id)
        {
            await _doctorCollection.DeleteOneAsync(x => x.Id == id);
            await InvalidateDoctorCacheAsync(id);
        }
        public Task<List<ResultDoctorDto>> GetAllAsync() =>
            _cache.GetOrCreateAsync(
                AllDoctorsCacheKey,
                async cancellationToken =>
                {
                    var values = await _doctorCollection.Find(x => true)
                        .ToListAsync(cancellationToken);
                    // Doctor.Id is the MongoDB ObjectId; it must be mapped explicitly
                    // because the API contract exposes the same value as DoctorId.
                    return values.Select(doctor => new ResultDoctorDto(
                        doctor.Id,
                        doctor.Name,
                        doctor.Surname,
                        doctor.BranchId,
                        doctor.ImageUrl,
                        doctor.ExperienceYear,
                        doctor.PricePerHour)).ToList();
                },
                _cacheTtl);

        public Task<GetByIdDoctorDto> GetByIdAsync(string id) =>
            _cache.GetOrCreateAsync(
                $"doctors:{id}:v1",
                async cancellationToken =>
                {
                    var value = await _doctorCollection.Find(x => x.Id == id)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (value is null)
                        throw new KeyNotFoundException($"Doctor '{id}' was not found.");
                    return value.Adapt<GetByIdDoctorDto>();
                },
                _cacheTtl);

        public async Task<GetDoctorNameAndSurnameByIdDto?> GetDoctorByIdAsync(string id)
        {
            var value = await _doctorCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (value is null)
            {
                return null;
            }

            using var request = new HttpRequestMessage(HttpMethod.Get, $"api/branches/{value.BranchId}");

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

        public async Task<string?> GetBranchIdAsync(string doctorId)
        {
            var doctor = await _doctorCollection
                .Find(x => x.Id == doctorId)
                .FirstOrDefaultAsync();

            return doctor?.BranchId;
        }


        public async Task<DoctorAppointmentDetailsDto?> GetAppointmentDetailsAsync(string doctorId)
        {
            var doctor = await _doctorCollection
                .Find(x => x.Id == doctorId && x.Status)
                .FirstOrDefaultAsync();

            if (doctor is null || string.IsNullOrWhiteSpace(doctor.BranchId))
                return null;

            return new DoctorAppointmentDetailsDto(
                doctor.Id,
                doctor.BranchId,
                doctor.PricePerHour);
        }

        public async Task<DoctorSignalRMembershipDto?> GetSignalRMembershipByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            var normalizedEmail = email.Trim();
            var emailFilter = Builders<Doctor>.Filter.Regex(
                x => x.Email,
                new MongoDB.Bson.BsonRegularExpression(
                    $"^{Regex.Escape(normalizedEmail)}$", "i"));

            var doctor = await _doctorCollection
                .Find(emailFilter)
                .FirstOrDefaultAsync();

            if (doctor is null || !doctor.Status || string.IsNullOrWhiteSpace(doctor.BranchId))
            {
                return null;
            }

            return new DoctorSignalRMembershipDto(doctor.Id, doctor.BranchId);
        }

        public async Task UpdateAsync(UpdateDoctorDto dto)
        {
            var entity = dto.Adapt<Doctor>();
            await _doctorCollection.ReplaceOneAsync(x => x.Id == dto.Id, entity);
            await InvalidateDoctorCacheAsync(dto.Id);
        }

        private async Task InvalidateDoctorCacheAsync(string id)
        {
            await _cache.RemoveAsync(AllDoctorsCacheKey);
            await _cache.RemoveAsync($"doctors:{id}:v1");
        }
    }
}
