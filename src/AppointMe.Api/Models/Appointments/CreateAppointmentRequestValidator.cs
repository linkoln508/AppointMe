using FluentValidation;

namespace AppointMe.Api.Models.Appointments;

public class CreateAppointmentRequestValidator : AbstractValidator<CreateAppointmentRequest>
{
    public CreateAppointmentRequestValidator()
    {
        RuleFor(x => x.BusinessId).NotEmpty();

        RuleFor(x => x.ServiceId).NotEmpty();

        RuleFor(x => x.StartTime).NotEmpty();
    }
}
