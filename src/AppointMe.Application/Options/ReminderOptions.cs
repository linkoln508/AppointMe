using System.ComponentModel.DataAnnotations;

namespace AppointMe.Application.Options;

public class ReminderOptions
{
    public const string SectionName = "Reminders";

    [Range(typeof(TimeSpan), "00:01:00", "7.00:00:00")]
    public TimeSpan Offset { get; set; } = TimeSpan.FromHours(24);
}