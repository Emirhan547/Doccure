using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.Appointments.Commands.CreateAppointment
{
    public sealed class CreateAppointmentCommandValidator : AbstractValidator<CreateAppointmentCommand>
    {
        public CreateAppointmentCommandValidator()
        {
            RuleFor(x => x.DoctorId).NotEmpty().MaximumLength(100);
            RuleFor(x => x.PatientId).NotEmpty().MaximumLength(450);
            RuleFor(x => x.AppointmentDate).NotEmpty();
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        }
    }
}