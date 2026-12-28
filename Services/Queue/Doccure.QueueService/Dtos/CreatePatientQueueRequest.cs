namespace Doccure.QueueService.Dtos;

public sealed record CreatePatientQueueRequest(
    string PatientName,
    int QueueNumber,
    string? PatientId,
    string? BranchId,
    string? BranchName,
    string? AppointmentTime);
