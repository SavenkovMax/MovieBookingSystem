using FluentValidation;
using MovieBookingSystem.API.Models.City;

namespace MovieBookingSystem.API.Validators.City;

public class AddCityValidator : AbstractValidator<AddCityRequest>
{
    public AddCityValidator()
    {
        RuleFor(x => x.CityName)
            .NotEmpty().WithMessage("City name is required")
            .Length(1, 100).WithMessage("City name must be between 1 and 100 chars long");
    }
}
