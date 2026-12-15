using FluentValidation;

namespace AppointMe.Api.Models.Services
{
    // Правила для создания услуги
    public class CreateServiceRequestValidator : AbstractValidator<CreateServiceRequest>
    {
        public CreateServiceRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .Length(2, 200);

            RuleFor(x => x.Price)
                .InclusiveBetween(0.01m, 10000m);

            RuleFor(x => x.DurationMinutes)
                .InclusiveBetween(5, 480)
                .Must(minutes => minutes % 5 == 0)   // своё правило
                .WithMessage("Тривалість має бути кратною 5 хвилинам.");
        }
    }
}