using System.ComponentModel.DataAnnotations;
using Doccure.WebUI.Dtos.DoctorDtos;
using Doccure.WebUI.Dtos.PatientServices;

namespace Doccure.WebUI.ViewModels.Appointments;

public sealed class CreateAppointmentViewModel
{
    [Required(ErrorMessage = "Doktor seçmelisin.")]
    public string DoctorId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
    public DateTime AppointmentDate { get; set; } = DateTime.Now.AddDays(1);

    public string? PatientId { get; set; }
    public List<ResultDoctorDto> Doctors { get; set; } = [];
    public List<ResultPatientDto> Patients { get; set; } = [];
    public bool IsAdmin { get; set; }
}
