namespace Doccure.QueueService.Services;

public sealed record AppointmentEventNotification(
    Guid EventId,
    int AppointmentId,
    string DoctorId,
    string PatientId,
    string? BranchId,
    DateTime AppointmentDate,
    decimal Price,
    string Status,
    DateTime OccurredOnUtc,
    DateTime? CancelledAtUtc = null,
    string? CancellationReason = null);
