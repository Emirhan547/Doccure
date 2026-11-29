using Doccure.AppointmentService.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Doccure.AppointmentService.Context
{
    public class AppointmentContext : DbContext
    {
        public AppointmentContext(DbContextOptions options) : base(options)
        {
        }

     public DbSet<Appointment> Appointments { get; set; }
     public DbSet<AppointmentDetail> AppointmentDetails { get; set; }
     public DbSet<DoctorSchedule> DoctorSchedules  { get; set; }
    }
}
