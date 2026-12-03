using FluentValidation;
using FluentValidation.Results;
using Informator.Application.Common.Errors;
using Informator.Application.Common.Security;
using Informator.Application.Users;
using Informator.Domain.Entities;

namespace Informator.Application.Auth;

public class AuthService(IValidator<RegisterUserCommand> validator, IUserRepository userRepository, IIdentityPasswordHasher identityPasswordHasher)
{
    public async Task<RegisterUserResult> RegisterAsync(RegisterUserCommand request, CancellationToken ct)
    {
        ValidationResult result = validator.Validate(request);
        if (result.IsValid == false) throw AppException.Validation(string.Join(Environment.NewLine, result.Errors.Select(x => x.ErrorMessage)));

        var normalzedEmail = request.Email.ToLowerInvariant().Trim();

        if (await userRepository.GetUserByEmailAsync(normalzedEmail, ct) != null) throw AppException.Conflict("There is a existing user with this email.");

        User user = new User
        {
            Email = normalzedEmail,
            PasswordHash = identityPasswordHasher.Hash(request.Password)
        };

        userRepository.AddUser(user);
        await userRepository.SaveChangesAsync(ct);

        return new RegisterUserResult(user.Id, user.Email);
    }
}
