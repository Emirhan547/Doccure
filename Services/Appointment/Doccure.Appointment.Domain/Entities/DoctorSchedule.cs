using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Domain.Entities
{
    public class DoctorSchedule
    {
        public int DoctorScheduleId { get; set; }

        public string DoctorId { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public bool IsAvailable { get; set; }

        public int? AppointmentId { get; set; }

        public Appointment? Appointment { get; set; }
    }
}
