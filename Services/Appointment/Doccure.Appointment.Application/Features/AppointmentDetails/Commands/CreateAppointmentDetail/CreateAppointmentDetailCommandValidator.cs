using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.AppointmentDetails.Commands.CreateAppointmentDetail
{
    public sealed class CreateAppointmentDetailCommandValidator : AbstractValidator<CreateAppointmentDetailCommand>
    {
        public CreateAppointmentDetailCommandValidator()
        {
            RuleFor(x => x.AppointmentId).GreaterThan(0);
            RuleFor(x => x.Complaint).NotEmpty().MaximumLength(2000);
            RuleFor(x => x.Notes).MaximumLength(4000);
            RuleFor(x => x.Diagnosis).MaximumLength(2000);
            RuleFor(x => x.Prescription).MaximumLength(4000);
        }
    }
}
