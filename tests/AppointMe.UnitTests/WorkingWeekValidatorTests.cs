using AppointMe.Api.Models.Schedule;
using FluentValidation.TestHelper;

namespace AppointMe.UnitTests;

public class WorkingWeekValidatorTests
{
    private readonly WorkingWeekValidator _validator = new WorkingWeekValidator();

    // пн-пт 9-18, сб+вс выходные
    private static List<WorkingDayDto> ValidWeek()
    {
        var week = new List<WorkingDayDto>();

        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            var isWeekend = day == DayOfWeek.Saturday || day == DayOfWeek.Sunday;

            week.Add(new WorkingDayDto
            {
                DayOfWeek = day,
                IsClosed = isWeekend,
                OpenTime = isWeekend ? null : new TimeOnly(9, 0),
                CloseTime = isWeekend ? null : new TimeOnly(18, 0)
            });
        }

        return week;
    }

    [Fact]
    public void FullWeek_HasNoErrors()
    {
        var week = ValidWeek();

        var result = _validator.TestValidate(week);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void SixDays_HasError()
    {
        var week = ValidWeek();
        week.RemoveAt(0);

        var result = _validator.TestValidate(week);

        result.ShouldHaveValidationErrorFor("days");
    }

    [Fact]
    public void DuplicateDay_HasError()
    {
        var week = ValidWeek();
        week[1].DayOfWeek = week[0].DayOfWeek;

        var result = _validator.TestValidate(week);

        result.ShouldHaveValidationErrorFor("days");
    }
}