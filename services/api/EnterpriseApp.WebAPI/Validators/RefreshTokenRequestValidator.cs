using FluentValidation;
using EnterpriseApp.Core.DTOs.Auth;

namespace EnterpriseApp.WebAPI.Validators;

public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required.");
    }
}
