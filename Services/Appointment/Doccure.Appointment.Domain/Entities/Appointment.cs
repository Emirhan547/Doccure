namespace Doccure.Appointment.Domain.Entities;

public class Appointment
{
    public int AppointmentId { get; set; }
    public string DoctorId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string? BranchId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = "Pending";
    public decimal Price { get; set; }
    public AppointmentDetail? AppointmentDetail { get; set; }
    public ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();
}
