using FluentValidation;
using MovieBookingSystem.API.Models.Movie;

namespace MovieBookingSystem.API.Validators.Movie;

internal class AddMovieValidator : AbstractValidator<AddMovieRequest>
{
    public AddMovieValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .Length(1, 100).WithMessage("Title must be between 1 and 100 chars long");

        RuleFor(x => x.DurationInMinutes)
            .GreaterThan(0).WithMessage("Duration must be positive number");

        RuleFor(x => x.Genres)
            .Must(genres => genres is not null && genres.Length != 0)
            .WithMessage("At least one genre is required")
            .ForEach(genre =>
                    genre.NotEmpty().WithMessage("Genre can't be an empty string")
                     .Length(1, 30).WithMessage("Each genre must be between 1 and 30 chars long"));
    }
}
