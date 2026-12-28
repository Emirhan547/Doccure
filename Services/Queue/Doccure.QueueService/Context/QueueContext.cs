
using Doccure.QueueService.Entities;
using Microsoft.EntityFrameworkCore;

namespace Doccure.QueueService.Context;

public class QueueContext(DbContextOptions<QueueContext> options)
    : DbContext(options)
{
    public DbSet<PatientQueue> PatientQueues =>
        Set<PatientQueue>();

    public DbSet<ScheduledAppointmentProjection> ScheduledAppointments =>
        Set<ScheduledAppointmentProjection>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PatientQueue>(entity =>
        {
            entity.Property(x => x.PatientId).HasMaxLength(450);
            entity.Property(x => x.BranchId).HasMaxLength(100);
        });

        modelBuilder.Entity<ScheduledAppointmentProjection>(entity =>
        {
            entity.ToTable("ScheduledAppointments");

            entity.HasKey(x => x.AppointmentId);

            entity.HasIndex(x => x.EventId).IsUnique();

            entity.Property(x => x.DoctorId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.BranchId)
                .HasMaxLength(100);

            entity.Property(x => x.PatientId)
                .HasMaxLength(450)
                .IsRequired();

            entity.Property(x => x.Price)
                .HasPrecision(18, 2);

            entity.Property(x => x.Status)
                .HasMaxLength(40)
                .IsRequired();

            entity.HasIndex(x => x.NotificationLockedUntilUtc);
        });
    }
}
