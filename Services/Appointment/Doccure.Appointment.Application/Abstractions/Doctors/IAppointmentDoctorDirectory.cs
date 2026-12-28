namespace Doccure.Appointment.Application.Abstractions.Doctors;

public interface IAppointmentDoctorDirectory
{
    Task<DoctorAppointmentDetails?> GetDoctorAppointmentDetailsAsync(string doctorId,CancellationToken cancellationToken = default);
    Task<AppointmentDoctorMembership?> GetCurrentDoctorMembershipAsync(string accessToken,CancellationToken cancellationToken = default);
}
