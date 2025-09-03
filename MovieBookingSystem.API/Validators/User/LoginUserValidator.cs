using FluentValidation;
using MovieBookingSystem.API.Models.User;

namespace MovieBookingSystem.API.Validators.User;

internal class LoginUserValidator : AbstractValidator<LoginUserRequest>
{
    public LoginUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");
    }
}
