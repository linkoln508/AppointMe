namespace AppointMe.Api.Models.Schedule;

// Свободные слоты на один день
public static class SlotCalculator
{
    public static List<TimeOnly> GetAvailableSlots(
        WorkingDayDto day, // расписание
        int durationMinutes,
        List<TimeRange> busy,       // чужие записи
        DateTime now,
        DateOnly date)
    {
        var slots = new List<TimeOnly>(); // свободное время (спеисок)

        if (day.IsClosed)
        {
            return slots;
        }

        var open = day.OpenTime!.Value;
        var close = day.CloseTime!.Value;
        var dayMinutes = (close - open).TotalMinutes;

        for (int m = 0; m + durationMinutes <= dayMinutes; m += durationMinutes)
        {
            var start = open.AddMinutes(m);
            
            var slotDateTime = date.ToDateTime(start);
            if(slotDateTime <= now)
            {
                continue;
            }

            var slot = new TimeRange { Start = start, End = start.AddMinutes(durationMinutes) };

            if (day.BreakStart != null && day.BreakEnd != null)
            {
                var brk = new TimeRange { Start = day.BreakStart.Value, End = day.BreakEnd.Value };

                if (slot.Overlaps(brk))
                {
                    continue;
                }
            }

            if (busy.Any(appointment => slot.Overlaps(appointment)))
            {
                continue;
            }

            slots.Add(start);
        }
        
        return slots;
    }
}