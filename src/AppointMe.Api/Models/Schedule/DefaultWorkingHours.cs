

namespace AppointMe.Api.Models.Schedule;

public static class DefaultWorkingHours
{
    // Расписание по умолчанию
    public static List<WorkingHours> For(Guid businessId)
    {
        var week = new List<WorkingHours>();

        for (int i = 0; i < 7; i++)
        {
            var day = (DayOfWeek)i;

            var isWeekend = day == DayOfWeek.Saturday || day == DayOfWeek.Sunday;

            if (isWeekend)
            {
                week.Add(new WorkingHours
                {
                   BusinessId = businessId,
                   DayOfWeek = day,
                   IsClosed = true 
                });
            }
            else
            {
                week.Add(new WorkingHours
                {
                   BusinessId = businessId,
                   DayOfWeek = day, 
                   IsClosed = false,
                   OpenTime = new TimeOnly(9, 0), 
                   CloseTime = new TimeOnly(17, 0) 
                });
            }
        }

        return week;
    }
}