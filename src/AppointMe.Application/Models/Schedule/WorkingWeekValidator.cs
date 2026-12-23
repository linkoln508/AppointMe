using FluentValidation;

namespace AppointMe.Application.Models.Schedule;

public class WorkingWeekValidator : AbstractValidator<List<WorkingDayDto>>
{
    public WorkingWeekValidator()
    {
        RuleFor(days => days)
            .Must(days => days.Count == 7)
            .WithMessage("Тиждень має містити рівно 7 днів.")
            .OverridePropertyName("days");

        RuleFor(days => days)
            .Must(days => days.Select(d => d.DayOfWeek).Distinct().Count() == days.Count)
            .WithMessage("Кожен день тижня має бути лише один раз.")
            .OverridePropertyName("days");

        RuleForEach(days => days)
            .SetValidator(new WorkingDayDtoValidator())
            .OverridePropertyName("days");
    }
}