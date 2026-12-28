
namespace Doccure.Appointment.Application.Dtos.AppointmentDetailDtos;

public sealed record ResultAppointmentDetailDto(int AppointmentDetailId,int AppointmentId,string Complaint,
                                                string Notes,
                                                string Diagnosis,
                                                string Prescription,
                                                bool IsFirstVisit,
                                                DateTime? CompletedDate);
