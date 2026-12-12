using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.Appointment.Infrastructure.Persistence.Repositories;

public sealed class AppointmentRepository(AppointmentDbContext context) : IAppointmentRepository
{
    public async Task<IReadOnlyList<Appointment>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Appointments
            .AsNoTracking()
            .OrderByDescending(x => x.AppointmentDate)
            .ToListAsync(cancellationToken);
    }

    public Task<Appointment?> GetByIdAsync(
        int appointmentId,
        CancellationToken cancellationToken = default)
    {
        return context.Appointments
            .Include(x => x.AppointmentDetail)
            .FirstOrDefaultAsync(x => x.AppointmentId == appointmentId, cancellationToken);
    }

    public Task<Appointment?> GetLastByPatientIdAsync(
        string patientId,
        CancellationToken cancellationToken = default)
    {
        return context.Appointments
            .AsNoTracking()
            .Include(x => x.AppointmentDetail)
            .Where(x => x.PatientId == patientId)
            .OrderByDescending(x => x.AppointmentDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        await context.Appointments.AddAsync(appointment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        context.Appointments.Update(appointment);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Appointment appointment, CancellationToken cancellationToken = default)
    {
        context.Appointments.Remove(appointment);
        await context.SaveChangesAsync(cancellationToken);
    }
}
