namespace Doccure.Appointment.Application.Abstractions.Patients;

public interface IAppointmentPatientDirectory
{
    Task<bool> ExistsAsync(string patientAppUserId,string accessToken,CancellationToken cancellationToken = default);
}
