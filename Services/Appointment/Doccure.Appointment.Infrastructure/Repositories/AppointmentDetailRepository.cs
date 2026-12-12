using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.Appointment.Infrastructure.Persistence.Repositories;

public sealed class AppointmentDetailRepository(AppointmentDbContext context) : IAppointmentDetailRepository
{
    public Task<AppointmentDetail?> GetByAppointmentIdAsync(
        int appointmentId,
        CancellationToken cancellationToken = default)
    {
        return context.AppointmentDetails
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AppointmentId == appointmentId, cancellationToken);
    }

    public Task<AppointmentDetail?> GetByIdAsync(
        int appointmentDetailId,
        CancellationToken cancellationToken = default)
    {
        return context.AppointmentDetails
            .FirstOrDefaultAsync(x => x.AppointmentDetailId == appointmentDetailId, cancellationToken);
    }

    public async Task AddAsync(
        AppointmentDetail appointmentDetail,
        CancellationToken cancellationToken = default)
    {
        await context.AppointmentDetails.AddAsync(appointmentDetail, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        AppointmentDetail appointmentDetail,
        CancellationToken cancellationToken = default)
    {
        context.AppointmentDetails.Update(appointmentDetail);
        await context.SaveChangesAsync(cancellationToken);
    }
}
