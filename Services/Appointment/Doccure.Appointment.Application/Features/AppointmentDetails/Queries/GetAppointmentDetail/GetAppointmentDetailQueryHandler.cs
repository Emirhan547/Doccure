using Doccure.Appointment.Application.Abstractions.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.AppointmentDetails.Queries.GetAppointmentDetail;

public sealed class GetAppointmentDetailQueryHandler(IAppointmentDetailRepository appointmentDetailRepository)
    : IRequestHandler<GetAppointmentDetailQuery, ResultAppointmentDetailDto?>
{
    public async Task<ResultAppointmentDetailDto?> Handle(
        GetAppointmentDetailQuery request,
        CancellationToken cancellationToken)
    {
        var detail = await appointmentDetailRepository.GetByAppointmentIdAsync(
            request.AppointmentId, cancellationToken);

        return detail?.Adapt<ResultAppointmentDetailDto>();
    }
}

