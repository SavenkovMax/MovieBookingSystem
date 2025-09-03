using FluentValidation;
using MovieBookingSystem.API.Models.User;
using System.Text.RegularExpressions;

namespace MovieBookingSystem.API.Validators.User;

public class AddPhoneValidator : AbstractValidator<AddPhoneRequest>
{
    public AddPhoneValidator()
    {
        RuleFor(x => x.Phone)
            .Matches(new Regex("^\\+?[1-9][0-9]{7,14}$")).WithMessage("Invalid phone number format");
    }
}
