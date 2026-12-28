using Doccure.WebUI.Dtos.QueueDtos;

namespace Doccure.WebUI.Services.QueueServices;

public interface IQueueService
{
    Task<List<ResultPatientQueueDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ResultPatientQueueDto?> GetCurrentAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(CreatePatientQueueRequest request, CancellationToken cancellationToken = default);
    Task CallPatientAsync(int patientQueueId, CancellationToken cancellationToken = default);
}
