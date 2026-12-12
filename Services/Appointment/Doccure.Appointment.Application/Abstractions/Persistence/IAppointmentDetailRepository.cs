

namespace Doccure.Appointment.Application.Abstractions.Persistence
{
    public interface IAppointmentDetailRepository
    {
        Task<Domain.Entities.AppointmentDetail?> GetByAppointmentIdAsync(int appointmentId, CancellationToken cancellationToken = default);

        Task<Domain.Entities.AppointmentDetail?> GetByIdAsync(int appointmentDetailId, CancellationToken cancellationToken = default);

        Task AddAsync(Domain.Entities.AppointmentDetail appointmentDetail, CancellationToken cancellationToken = default);

        Task UpdateAsync(Domain.Entities.AppointmentDetail appointmentDetail, CancellationToken cancellationToken = default);
    }
}
