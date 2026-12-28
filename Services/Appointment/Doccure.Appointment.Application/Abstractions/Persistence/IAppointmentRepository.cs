namespace Doccure.Appointment.Application.Abstractions.Persistence;

public interface IAppointmentRepository
{
    Task<IReadOnlyList<Domain.Entities.Appointment>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Domain.Entities.Appointment>> GetByDoctorIdAsync(string doctorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Domain.Entities.Appointment>> GetByPatientIdAsync(string patientId, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Appointment?> GetByIdAsync(int appointmentId, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Appointment?> GetByIdAndDoctorIdAsync(int appointmentId, string doctorId, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Appointment?> GetLastByPatientIdAsync(string patientId, CancellationToken cancellationToken = default);
    Task AddAsync(Domain.Entities.Appointment appointment, CancellationToken cancellationToken = default);
    Task UpdateAsync(Domain.Entities.Appointment appointment, CancellationToken cancellationToken = default);
    Task DeleteAsync(Domain.Entities.Appointment appointment, CancellationToken cancellationToken = default);
}
