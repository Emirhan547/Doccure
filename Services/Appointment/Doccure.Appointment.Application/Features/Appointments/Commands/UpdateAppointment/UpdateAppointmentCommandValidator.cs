using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.Appointments.Commands.UpdateAppointment
{
    public sealed class UpdateAppointmentCommandValidator : AbstractValidator<UpdateAppointmentCommand>
    {
        private static readonly string[] AllowedStatuses = ["Pending", "Approved", "Cancelled"];

        public UpdateAppointmentCommandValidator()
        {
            RuleFor(x => x.AppointmentId).GreaterThan(0);
            RuleFor(x => x.AppointmentDate).NotEmpty();
            RuleFor(x => x.Status)
                .NotEmpty()
                .Must(status => AllowedStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Status must be Pending, Approved or Cancelled.");
        }
    }

}