namespace Doccure.PatientService.Dtos.PatientDtos;
public sealed class DoctorPatientDto
{
    public string AppUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? BloodGroup { get; set; }
    public string? ImageUrl { get; set; }
    public string? City { get; set; }
    public string? Address { get; set; }
    public int AppointmentCount { get; set; }
    public int LastAppointmentId { get; set; }
    public DateTime? LastAppointmentDate { get; set; }
    public string? LastAppointmentStatus { get; set; }
}
