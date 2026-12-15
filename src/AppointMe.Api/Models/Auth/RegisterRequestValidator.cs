using AppointMe.Api.Auth;
using FluentValidation;

namespace AppointMe.Api.Models.Auth;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Password)
            .NotEmpty();

        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.AccountType)
            .NotEmpty()
            .Must(type => type == Roles.Customer || type == Roles.BusinessOwner)
            .WithMessage("Тип акаунта має бути Customer або BusinessOwner.");
    }
}
