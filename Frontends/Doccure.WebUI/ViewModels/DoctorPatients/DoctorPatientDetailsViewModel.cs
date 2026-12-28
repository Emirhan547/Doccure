using Doccure.WebUI.Dtos.AppointmentDtos;
using Doccure.WebUI.Dtos.PatientServices;
using Doccure.WebUI.Dtos.PrescriptionDtos;

namespace Doccure.WebUI.ViewModels.DoctorPatients;

public sealed class DoctorPatientDetailsViewModel
{
    public DoctorPatientDto Patient { get; init; } = new();
    public IReadOnlyList<ResultAppointmentDto> Appointments { get; init; } = [];
    public IReadOnlyList<ResultPrescriptionDto> Prescriptions { get; init; } = [];
}
