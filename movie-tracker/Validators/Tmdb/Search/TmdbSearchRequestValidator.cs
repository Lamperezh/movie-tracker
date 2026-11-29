using FluentValidation;
using Persistence.DTOs.Tmdb.Search;

namespace movie_tracker.Validators.Tmdb.Search;

public class TmdbSearchRequestValidator : AbstractValidator<TmdbSearchRequestDto>
{
    public TmdbSearchRequestValidator()
    {
        RuleFor(x => x.Query)
            .NotEmpty()
            .WithMessage("Search query is required.")
            .MaximumLength(200)
            .WithMessage("Search query must not exceed 200 characters.");

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page must be greater than or equal to 1.");

        RuleFor(x => x.Language)
            .NotEmpty()
            .WithMessage("Language is required.")
            .MaximumLength(10)
            .WithMessage("Language must not exceed 10 characters.");
    }
}