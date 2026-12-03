using FluentValidation;

namespace Informator.Application.Auth;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Email).MaximumLength(254).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).MinimumLength(8).NotEmpty();
    }
}
