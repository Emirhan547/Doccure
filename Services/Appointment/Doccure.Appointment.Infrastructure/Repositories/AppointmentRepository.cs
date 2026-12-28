using Doccure.Appointment.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Doccure.Appointment.Infrastructure.Persistence.Repositories;

public sealed class AppointmentRepository(AppointmentDbContext context) : IAppointmentRepository
{
    public async Task<IReadOnlyList<Domain.Entities.Appointment>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Appointments.AsNoTracking().OrderByDescending(x => x.AppointmentDate).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Domain.Entities.Appointment>> GetByDoctorIdAsync(string doctorId, CancellationToken cancellationToken = default)
    {
        return await context.Appointments.AsNoTracking().Where(x => x.DoctorId == doctorId).OrderByDescending(x => x.AppointmentDate).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Domain.Entities.Appointment>> GetByPatientIdAsync(string patientId, CancellationToken cancellationToken = default)
    {
        return await context.Appointments.AsNoTracking().Where(x => x.PatientId == patientId).OrderByDescending(x => x.AppointmentDate).ToListAsync(cancellationToken);
    }
    public Task<Domain.Entities.Appointment?> GetByIdAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        return context.Appointments.Include(x => x.AppointmentDetail).FirstOrDefaultAsync(x => x.AppointmentId == appointmentId, cancellationToken);
    }

    public Task<Domain.Entities.Appointment?> GetByIdAndDoctorIdAsync(
        int appointmentId,
        string doctorId,
        CancellationToken cancellationToken = default)
    {
        return context.Appointments
            .AsNoTracking()
            .Include(x => x.AppointmentDetail)
            .FirstOrDefaultAsync(
                x => x.AppointmentId == appointmentId && x.DoctorId == doctorId,
                cancellationToken);
    }
    public Task<Domain.Entities.Appointment?> GetLastByPatientIdAsync(string patientId, CancellationToken cancellationToken = default)
    {
        return context.Appointments.AsNoTracking().Include(x => x.AppointmentDetail).Where(x => x.PatientId == patientId).OrderByDescending(x => x.AppointmentDate).FirstOrDefaultAsync(cancellationToken);
    }
    public async Task AddAsync(Domain.Entities.Appointment appointment, CancellationToken cancellationToken = default)
    {
        await context.Appointments.AddAsync(appointment, cancellationToken);
    }
    public Task UpdateAsync(Domain.Entities.Appointment appointment, CancellationToken cancellationToken = default)
    {
        context.Appointments.Update(appointment);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Domain.Entities.Appointment appointment, CancellationToken cancellationToken = default)
    {
        context.Appointments.Remove(appointment);
        return Task.CompletedTask;
    }
}
