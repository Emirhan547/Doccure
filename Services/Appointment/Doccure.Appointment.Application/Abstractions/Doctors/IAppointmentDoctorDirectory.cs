

namespace Doccure.Appointment.Application.Abstractions.Doctors;

public interface IAppointmentDoctorDirectory
{
    Task<string> GetBranchIdAsync(string doctorId, CancellationToken cancellationToken = default);
}
