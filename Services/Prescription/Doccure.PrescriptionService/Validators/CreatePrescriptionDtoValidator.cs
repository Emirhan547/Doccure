using Doccure.PrescriptionService.Dtos.PrescriptionDtos;
using FluentValidation;

namespace Doccure.PrescriptionService.Validators;

public sealed class CreatePrescriptionDtoValidator : AbstractValidator<CreatePrescriptionDto>
{
    public CreatePrescriptionDtoValidator()
    {
        RuleFor(x => x.AppointmentId).GreaterThan(0);
        RuleFor(x => x.PrescriptionItems)
            .NotNull()
            .NotEmpty()
            .Must(items => items is not null && items.Count <= 50)
            .WithMessage("A prescription must contain between 1 and 50 items.");

        RuleForEach(x => x.PrescriptionItems).ChildRules(item =>
        {
            item.RuleFor(x => x.MedicineName).NotEmpty().MaximumLength(200);
            item.RuleFor(x => x.Usage).NotEmpty().MaximumLength(500);
            item.RuleFor(x => x.Duration).NotEmpty().MaximumLength(100);
        });
    }
}
