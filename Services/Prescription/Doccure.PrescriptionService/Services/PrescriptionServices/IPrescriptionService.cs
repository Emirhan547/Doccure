using Doccure.PrescriptionService.Dtos.PrescriptionDtos;

namespace Doccure.PrescriptionService.Services.PrescriptionServices;

public interface IPrescriptionService
{
    Task CreateAsync(CreatePrescriptionDto dto);
    Task<ResultPrescriptionDto?> GetByAppointmentIdAsync(int appointmentId);
    Task<List<ResultPrescriptionDto>> GetByPatientIdAsync(string patientId);
    Task<List<ResultPrescriptionDto>> GetByDoctorIdAsync(string doctorId);
    Task<ResultPrescriptionDto?> GetByIdAsync(int id);
}
