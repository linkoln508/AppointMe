using FluentValidation;

namespace AppointMe.Application.Models.Businesses
{
    public class UpdateBusinessRequestValidator : AbstractValidator<UpdateBusinessRequest>
    {
        public UpdateBusinessRequestValidator()
        {
            RuleFor(x => x.CategoryId)
                .GreaterThan(0);

            RuleFor(x => x.Name)
                .NotEmpty()
                .Length(2, 200);

            RuleFor(x => x.City)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Address)
                .NotEmpty()
                .MaximumLength(300);

            RuleFor(x => x.Phone)
                .MaximumLength(30)
                .Matches(@"^[0-9 +]*$")
                .WithMessage("Телефон може містити лише цифри, пробіли та +.");
        }
    }
}