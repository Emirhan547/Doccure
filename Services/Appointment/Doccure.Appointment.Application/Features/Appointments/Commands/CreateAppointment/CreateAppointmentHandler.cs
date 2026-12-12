using Doccure.Appointment.Application.Abstractions.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.Appointments.Commands.CreateAppointment
{
    public sealed class CreateAppointmentCommandHandler(IAppointmentRepository appointmentRepository): IRequestHandler<CreateAppointmentCommand, int>
    {
        public async Task<int> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
        {
            var appointment = new Domain.Entities.Appointment
            {
                DoctorId = request.DoctorId,
                PatientId = request.PatientId,
                AppointmentDate = request.AppointmentDate,
                Price = request.Price,
                Status = "Pending"
            };

            await appointmentRepository.AddAsync(appointment, cancellationToken);
            return appointment.AppointmentId;
        }
    }
}
