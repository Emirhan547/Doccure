using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Dtos.AppointmentDetailDtos;
using Mapster;
using MediatR;

namespace Doccure.Appointment.Application.Features.AppointmentDetails.Queries.GetAppointmentDetail;

public sealed class GetAppointmentDetailQueryHandler(IAppointmentDetailRepository appointmentDetailRepository): IRequestHandler<GetAppointmentDetailQuery, ResultAppointmentDetailDto?>
{
    public async Task<ResultAppointmentDetailDto?> Handle(GetAppointmentDetailQuery request,CancellationToken cancellationToken)
    {
        var detail = await appointmentDetailRepository.GetByAppointmentIdAsync(request.AppointmentId, cancellationToken);
        return detail?.Adapt<ResultAppointmentDetailDto>();
    }
}

