using FluentValidation;
using FluentValidation.Results;
using Informator.Application.Common.Errors;
using Informator.Application.Common.Security;
using Informator.Application.Users;
using Informator.Domain.Entities;

namespace Informator.Application.Auth;

public class AuthService(IValidator<RegisterUserCommand> registerValidator,
                        IValidator<LoginCommand> loginValidator,
                        IUserRepository userRepository,
                        IIdentityPasswordHasher identityPasswordHasher,
                        IJwtTokenGenerator jwtTokenGenerator)
{
    public async Task<RegisterUserResult> RegisterAsync(RegisterUserCommand request, CancellationToken ct)
    {
        ValidationResult result = registerValidator.Validate(request);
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

    public async Task<LoginResult> LoginAsync(LoginCommand request, CancellationToken ct)
    {
        ValidationResult result = loginValidator.Validate(request);
        if (!result.IsValid) throw AppException.Validation(string.Join(Environment.NewLine, result.Errors.Select(x => x.ErrorMessage)));

        var normalizedEmail = request.Email.ToLowerInvariant().Trim();

        User? userToCheck = await userRepository.GetUserByEmailAsync(normalizedEmail, ct);
        if( userToCheck == null ) throw AppException.Unauthorized("Invalid email or password.");
        if(!identityPasswordHasher.Verify(userToCheck.PasswordHash, request.Password)) throw AppException.Unauthorized("Invalid email or password.");
        var data = jwtTokenGenerator.Generate(userToCheck);
        return new LoginResult(data.Token, data.ExpiresInMinutes );
    }

    public async Task<MeResult> MeAsync(int id, CancellationToken ct)
    {
        User? user = await userRepository.GetUserAsync(id, ct);
        if ( user == null ) throw AppException.Unauthorized("User not found.");

        return new MeResult(user.Id, user.Email);
    }
}
