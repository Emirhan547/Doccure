using Doccure.Appointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Doccure.Appointment.Infrastructure.Persistence;

public sealed class AppointmentDbContext(DbContextOptions<AppointmentDbContext> options)
    : DbContext(options)
{
    public DbSet<Domain.Entities.Appointment> Appointments => Set<Domain.Entities.Appointment>();

    public DbSet<AppointmentDetail> AppointmentDetails => Set<AppointmentDetail>();

    public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Domain.Entities.Appointment>(entity =>
        {
            entity.HasKey(x => x.AppointmentId);
            entity.Property(x => x.DoctorId).IsRequired();
            entity.Property(x => x.PatientId).IsRequired();
            entity.Property(x => x.Status).IsRequired();
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.HasOne(x => x.AppointmentDetail)
                .WithOne(x => x.Appointment)
                .HasForeignKey<AppointmentDetail>(x => x.AppointmentId);

            entity.HasMany(x => x.DoctorSchedules)
                .WithOne(x => x.Appointment)
                .HasForeignKey(x => x.AppointmentId);
        });

        modelBuilder.Entity<AppointmentDetail>(entity =>
        {
            entity.HasKey(x => x.AppointmentDetailId);
            entity.Property(x => x.Complaint).IsRequired();
            entity.Property(x => x.Notes).IsRequired();
            entity.Property(x => x.Diagnosis).IsRequired();
            entity.Property(x => x.Prescription).IsRequired();
        });

        modelBuilder.Entity<DoctorSchedule>(entity =>
        {
            entity.HasKey(x => x.DoctorScheduleId);
            entity.Property(x => x.DoctorId).IsRequired();
        });
    }
}
