using Microsoft.AspNetCore.Http.HttpResults;

namespace AppointMe.Api.Models.Schedule;

public static class WorkingWeekValidator
{
    public static string? Validate(List<WorkingDayDto> days)
    {
        if (days.Count != 7)
        {
            return "Week must have exactly 7 days.";
        }

        var uniqueDays = days.Select(d => d.DayOfWeek)
            .Distinct()
            .Count();

        if (uniqueDays != 7)
        {
            return "Each day must appear only once.";
        }

        foreach (var day in days)
        {
            if (day.IsClosed)
            {
                // У выходного нет никакого времени
                if (day.OpenTime != null || day.CloseTime != null ||
                    day.BreakStart != null || day.BreakEnd != null)
                {
                    return $"{day.DayOfWeek}: closed day must not have times.";
                }
            }
            else
            {
                // обязательно открытие и закрытие
                if (day.OpenTime == null || day.CloseTime == null)
                {
                    return $"{day.DayOfWeek}: open and close time are required.";
                }

                // открытие раньше закрытия
                if (day.OpenTime >= day.CloseTime)
                {
                    return $"{day.DayOfWeek}: open time must be before close time.";
                }

                // Перерыв либо целиком, либо нет совсем
                if ((day.BreakStart == null && day.BreakEnd != null) ||
                    (day.BreakStart != null && day.BreakEnd == null))
                {
                    return $"{day.DayOfWeek}: break needs both start and end.";
                }

                // Перерыв есть - проверяем его
                if (day.BreakStart != null)
                {
                    if (day.BreakStart >= day.BreakEnd)
                    {
                        return $"{day.DayOfWeek}: break start must be before break end.";
                    }

                    // перерыв внутри рабочего дня
                    if (day.BreakStart < day.OpenTime || day.BreakEnd > day.CloseTime)
                    {
                        return $"{day.DayOfWeek}: break must be inside open hours.";
                    }
                }
            }
        }
        return null;
    }
}