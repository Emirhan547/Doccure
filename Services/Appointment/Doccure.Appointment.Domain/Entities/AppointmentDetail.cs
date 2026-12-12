

namespace Doccure.Appointment.Domain.Entities;

public class AppointmentDetail
{
    public int AppointmentDetailId { get; set; }

    public int AppointmentId { get; set; }

    public string Complaint { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    public string Diagnosis { get; set; } = string.Empty;

    public string Prescription { get; set; } = string.Empty;

    public bool IsFirstVisit { get; set; }

    public DateTime? CompletedDate { get; set; }

    public Appointment Appointment { get; set; } = null!;
}
