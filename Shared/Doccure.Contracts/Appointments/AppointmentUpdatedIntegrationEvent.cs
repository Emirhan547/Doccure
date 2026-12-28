using Doccure.Contracts.IntegrationEvents;

namespace Doccure.Contracts.Appointments;

public sealed record AppointmentUpdatedIntegrationEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    int AppointmentId,
    string DoctorId,
    string PatientId,
    DateTime AppointmentDate,
    string Status,
    decimal Price,
    string? BranchId = null) : IIntegrationEvent;
