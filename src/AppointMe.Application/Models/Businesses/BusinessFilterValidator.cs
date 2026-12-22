using FluentValidation;

namespace AppointMe.Application.Models.Businesses;

public class BusinessFilterValidator : AbstractValidator<BusinessFilter>
{
    public BusinessFilterValidator()
    {
        RuleFor(x => x.Sort)
            .Must(sort => BusinessFilter.AllowedSorts.Contains(sort))
            .WithMessage("sort must be one of: name, -name, newest.");

        RuleFor(x => x.City)
            .MaximumLength(100);

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .When(x => x.CategoryId != null);
    }
}
