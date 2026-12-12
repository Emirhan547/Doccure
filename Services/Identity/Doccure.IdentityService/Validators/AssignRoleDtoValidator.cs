using Doccure.IdentityService.Dtos;
using FluentValidation;

namespace Doccure.IdentityService.Validators;

public sealed class AssignRoleDtoValidator : AbstractValidator<AssignRoleDto>
{
    public AssignRoleDtoValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().MaximumLength(450);
        RuleFor(x => x.RoleName)
            .NotEmpty()
            .MaximumLength(50)
            .Matches("^[a-zA-Z][a-zA-Z0-9_-]*$");
    }
}
