using Doccure.Contracts.IntegrationEvents;

namespace Doccure.Contracts.Appointments;

public sealed record AppointmentCancelledIntegrationEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    int AppointmentId,
    string DoctorId,
    string PatientId,
    DateTime AppointmentDate,
    decimal Price,
    DateTime CancelledAtUtc,
    string? CancellationReason = null,
    string? BranchId = null) : IIntegrationEvent;
