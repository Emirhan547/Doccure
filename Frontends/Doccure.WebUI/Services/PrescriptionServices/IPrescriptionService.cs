using Doccure.WebUI.Dtos.PrescriptionDtos;

namespace Doccure.WebUI.Services.PrescriptionServices;

public interface IPrescriptionService
{
    Task<ResultPrescriptionDto?> GetByAppointmentIdAsync(
        int appointmentId,
        CancellationToken cancellationToken = default);

    Task<List<ResultPrescriptionDto>> GetMineAsync(CancellationToken cancellationToken = default);

    Task<List<ResultPrescriptionDto>> GetByPatientIdAsync(
        string patientId,
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        CreatePrescriptionDto request,
        CancellationToken cancellationToken = default);
}
