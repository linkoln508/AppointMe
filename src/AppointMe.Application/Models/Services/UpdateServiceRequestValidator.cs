using FluentValidation;

namespace AppointMe.Application.Models.Services
{
    public class UpdateServiceRequestValidator : AbstractValidator<UpdateServiceRequest>
    {
        public UpdateServiceRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .Length(2, 200);

            RuleFor(x => x.Price)
                .InclusiveBetween(0.01m, 10000m);

            RuleFor(x => x.DurationMinutes)
                .InclusiveBetween(5, 480)
                .Must(minutes => minutes % 5 == 0) 
                .WithMessage("Тривалість має бути кратною 5 хвилинам.");
        }
    }
}