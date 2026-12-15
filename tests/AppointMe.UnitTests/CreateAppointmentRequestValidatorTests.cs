using AppointMe.Api.Models.Appointments;
using FluentValidation.TestHelper;

namespace AppointMe.UnitTests;

public class CreateAppointmentRequestValidatorTests
{
    private readonly CreateAppointmentRequestValidator _validator = new CreateAppointmentRequestValidator();

    [Fact]
    public void ValidRequest_HasNoErrors()
    {
        var request = new CreateAppointmentRequest
        {
            BusinessId = Guid.NewGuid(),
            ServiceId = Guid.NewGuid(),
            StartTime = new DateTime(2026, 12, 20, 10, 0, 0)
        };

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyBusinessId_HasError()
    {
        var request = new CreateAppointmentRequest
        {
            BusinessId = Guid.Empty,
            ServiceId = Guid.NewGuid(),
            StartTime = new DateTime(2026, 12, 20, 10, 0, 0)
        };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.BusinessId);
    }
}