using Doccure.Appointment.Application.Abstractions.Persistence;
using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetLastAppointmentByPatientId
{
    public sealed class GetLastAppointmentByPatientIdQueryHandler(IAppointmentRepository appointmentRepository)
    : IRequestHandler<GetLastAppointmentByPatientIdQuery, LastAppointmentDto?>
    {
        public async Task<LastAppointmentDto?> Handle(
            GetLastAppointmentByPatientIdQuery request,
            CancellationToken cancellationToken)
        {
            var appointment = await appointmentRepository.GetLastByPatientIdAsync(request.PatientId, cancellationToken);
            if (appointment is null)
            {
                return null;
            }

            return new LastAppointmentDto(
                appointment.AppointmentId,
                appointment.DoctorId,
                appointment.BranchId,
                appointment.AppointmentDate,
                appointment.AppointmentDetail?.Diagnosis,
                appointment.Status);
        }
    }

}