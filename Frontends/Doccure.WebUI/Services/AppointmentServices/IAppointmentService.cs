using Doccure.WebUI.Dtos.AppointmentDtos;

namespace Doccure.WebUI.Services.AppointmentServices;

public interface IAppointmentService
{
    Task<List<ResultAppointmentDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<ResultAppointmentDto>> GetMineAsync(CancellationToken cancellationToken = default);
    Task<GetAppointmentByIdDto?> GetByIdAsync(int appointmentId, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(CreateAppointmentRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(UpdateAppointmentRequest request, CancellationToken cancellationToken = default);
    Task CancelAsync(int appointmentId, CancellationToken cancellationToken = default);
}
