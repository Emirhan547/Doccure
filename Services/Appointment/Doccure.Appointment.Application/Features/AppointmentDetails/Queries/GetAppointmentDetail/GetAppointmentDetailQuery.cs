using Doccure.Appointment.Application.Dtos.AppointmentDetailDtos;
using MediatR;


namespace Doccure.Appointment.Application.Features.AppointmentDetails.Queries.GetAppointmentDetail;
public sealed record GetAppointmentDetailQuery(int AppointmentId) : IRequest<ResultAppointmentDetailDto?>;

