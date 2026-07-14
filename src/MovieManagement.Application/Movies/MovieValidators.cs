using FluentValidation;

namespace MovieManagement.Application.Movies;

internal sealed class CreateMovieRequestValidator : AbstractValidator<CreateMovieRequest>
{
    public CreateMovieRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);    
        RuleFor(x => x.Director).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ReleaseDate).NotEqual(default(DateOnly)).WithMessage("Release date is required.");
        RuleFor(x => x.Genre).IsInEnum().WithMessage("Genre must be one of the supported values.");
        RuleFor(x => x.Synopsis).MaximumLength(2000);
    }
}

internal sealed class AddRatingRequestValidator : AbstractValidator<AddRatingRequest>
{
    public AddRatingRequestValidator()
    {
        RuleFor(x => x.Score).InclusiveBetween(1, 10);
    }
}