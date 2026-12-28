namespace Doccure.QueueService.Entities;

/// <summary>QueueService's local read model of appointments received as integration events.</summary>
public sealed class ScheduledAppointmentProjection
{
    public int AppointmentId { get; set; }

    /// <summary>The most recent integration event applied to this projection.</summary>
    public Guid EventId { get; set; }

    public string DoctorId { get; set; } = string.Empty;

    public string? BranchId { get; set; }

    public string PatientId { get; set; } = string.Empty;

    public DateTime AppointmentDate { get; set; }

    public decimal Price { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime ReceivedAtUtc { get; set; }

    public DateTime LastEventOccurredOnUtc { get; set; }

    public DateTime? NotificationSentAtUtc { get; set; }

    public Guid? LastNotifiedEventId { get; set; }

    public Guid? NotificationLockToken { get; set; }

    public DateTime? NotificationLockedUntilUtc { get; set; }
}
