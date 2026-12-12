using Doccure.Appointment.Application.Abstractions.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.AppointmentDetails.Commands.UpdateAppointmentDetail;

public sealed class UpdateAppointmentDetailCommandHandler(IAppointmentDetailRepository appointmentDetailRepository)
    : IRequestHandler<UpdateAppointmentDetailCommand>
{
    public async Task Handle(UpdateAppointmentDetailCommand request, CancellationToken cancellationToken)
    {
        var detail = await appointmentDetailRepository.GetByIdAsync(
            request.AppointmentDetailId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment detail '{request.AppointmentDetailId}' was not found.");

        detail.Complaint = request.Complaint;
        detail.Notes = request.Notes;
        detail.Diagnosis = request.Diagnosis;
        detail.Prescription = request.Prescription;

        await appointmentDetailRepository.UpdateAsync(detail, cancellationToken);
    }
}
