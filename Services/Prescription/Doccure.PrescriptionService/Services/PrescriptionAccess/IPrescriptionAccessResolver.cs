namespace Doccure.PrescriptionService.Services.PrescriptionAccess;

public sealed record PrescriptionAppointmentAccess(
    int AppointmentId,
    string DoctorId,
    string PatientId,
    string Status);

public interface IPrescriptionAccessResolver
{
    Task<PrescriptionAppointmentAccess?> GetAppointmentAsync(
        int appointmentId,
        string accessToken,
        CancellationToken cancellationToken = default);

    Task<string?> GetCurrentDoctorIdAsync(
        string accessToken,
        CancellationToken cancellationToken = default);
}
