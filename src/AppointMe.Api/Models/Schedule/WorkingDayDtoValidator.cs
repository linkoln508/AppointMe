using FluentValidation;

namespace AppointMe.Api.Models.Schedule;

public class WorkingDayDtoValidator : AbstractValidator<WorkingDayDto>
{
    public WorkingDayDtoValidator()
    {
        // закрыто
        When(d => d.IsClosed, () =>
        {
            RuleFor(d => d.OpenTime).Null();
            RuleFor(d => d.CloseTime).Null();
            RuleFor(d => d.BreakStart).Null();
            RuleFor(d => d.BreakEnd).Null();
        });

        When(d => !d.IsClosed, () =>
        {
            RuleFor(d => d.OpenTime).NotNull();
            RuleFor(d => d.CloseTime).NotNull();

            RuleFor(d => d.OpenTime)
                .LessThan(d => d.CloseTime)
                .When(d => d.OpenTime != null && d.CloseTime != null);

            RuleFor(d => d.BreakEnd).NotNull().When(d => d.BreakStart != null);
            RuleFor(d => d.BreakStart).NotNull().When(d => d.BreakEnd != null);

            // Когда всё заполненно
            When(d => d.OpenTime != null && d.CloseTime != null && d.BreakStart != null && d.BreakEnd != null, () =>
            {
                RuleFor(d => d.BreakStart).LessThan(d => d.BreakEnd);
                RuleFor(d => d.BreakStart).GreaterThanOrEqualTo(d => d.OpenTime);
                RuleFor(d => d.BreakEnd).LessThanOrEqualTo(d => d.CloseTime);
            });
        });
    }
}