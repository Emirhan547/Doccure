namespace Doccure.QueueService.Entities;

/// <summary>QueueService's local read model of appointments received as integration events.</summary>
public sealed class ScheduledAppointmentProjection
{
    public int AppointmentId { get; set; }

    public Guid EventId { get; set; }

    public string DoctorId { get; set; } = string.Empty;

    public string? BranchId { get; set; }

    public string PatientId { get; set; } = string.Empty;

    public DateTime AppointmentDate { get; set; }

    public decimal Price { get; set; }

    public DateTime ReceivedAtUtc { get; set; }

    public DateTime? NotificationSentAtUtc { get; set; }
}
