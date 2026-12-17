

using Doccure.Contracts.IntegrationEvents;

namespace Doccure.Contracts.Appointments;

public sealed record AppointmentCreatedIntegrationEvent(
    Guid EventId,
    DateTime OccurredOnUtc,
    int AppointmentId,
    string DoctorId,
    string PatientId,
    DateTime AppointmentDate,
    decimal Price,
    string? BranchId = null) : IIntegrationEvent;
