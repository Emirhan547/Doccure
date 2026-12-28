namespace Doccure.DoctorService.Dtos.DoctorDtos;

public sealed record DoctorAppointmentDetailsDto(
    string DoctorId,
    string BranchId,
    decimal PricePerHour);
