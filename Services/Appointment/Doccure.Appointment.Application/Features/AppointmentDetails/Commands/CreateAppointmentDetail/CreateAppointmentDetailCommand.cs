using MediatR;
namespace Doccure.Appointment.Application.Features.AppointmentDetails.Commands.CreateAppointmentDetail;
public sealed record CreateAppointmentDetailCommand(int AppointmentId,string Complaint,string Notes,string Diagnosis,string Prescription,
    bool IsFirstVisit) : IRequest<int>;
