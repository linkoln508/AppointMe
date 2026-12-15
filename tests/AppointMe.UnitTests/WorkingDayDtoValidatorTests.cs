using AppointMe.Api.Models.Schedule;
using FluentValidation.TestHelper;

namespace AppointMe.UnitTests;

public class WorkingDayDtoValidatorTests
{
    private readonly WorkingDayDtoValidator _validator = new WorkingDayDtoValidator();

    [Fact]
    public void NormalDay_HasNoErrors()
    {
        // день 9-18, перерыв 13-14
        var day = new WorkingDayDto
        {
            DayOfWeek = DayOfWeek.Monday,
            IsClosed = false,
            OpenTime = new TimeOnly(9, 0),
            CloseTime = new TimeOnly(18, 0),
            BreakStart = new TimeOnly(13, 0),
            BreakEnd = new TimeOnly(14, 0)
        };

        var result = _validator.TestValidate(day);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void OpenAfterClose_HasError()
    {
        // открытие 18, закрытие 9, без перерыва
        var day = new WorkingDayDto
        {
            DayOfWeek = DayOfWeek.Monday,
            IsClosed = false,
            OpenTime = new TimeOnly(18, 0),
            CloseTime = new TimeOnly(9, 0)
        };

        var result = _validator.TestValidate(day);

        result.ShouldHaveValidationErrorFor(d => d.OpenTime);
    }

    [Fact]
    public void BreakAfterClose_HasError()
    {
        // день 9-18, перерыв 19-20
        var day = new WorkingDayDto
        {
            DayOfWeek = DayOfWeek.Monday,
            IsClosed = false,
            OpenTime = new TimeOnly(9, 0),
            CloseTime = new TimeOnly(18, 0),
            BreakStart = new TimeOnly(19, 0),
            BreakEnd = new TimeOnly(20, 0)
        };

        var result = _validator.TestValidate(day);

        result.ShouldHaveValidationErrorFor(d => d.BreakEnd);
    }
}