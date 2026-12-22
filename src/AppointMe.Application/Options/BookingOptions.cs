using System.ComponentModel.DataAnnotations;

namespace AppointMe.Application.Options;

public class BookingOptions
{
    public const string SectionName = "Booking";

    [Range(1, 365)]
    public int MaxDaysAhead { get; set; } = 60;
}
