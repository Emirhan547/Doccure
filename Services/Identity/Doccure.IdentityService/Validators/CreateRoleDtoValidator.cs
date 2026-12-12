using Doccure.IdentityService.Dtos;
using FluentValidation;

namespace Doccure.IdentityService.Validators;

public sealed class CreateRoleDtoValidator : AbstractValidator<CreateRoleDto>
{
    public CreateRoleDtoValidator()
    {
        RuleFor(x => x.RoleName)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(50)
            .Matches("^[a-zA-Z][a-zA-Z0-9_-]*$")
            .WithMessage("Role name can contain letters, numbers, underscores and hyphens.");
    }
}
