using System.ComponentModel.DataAnnotations;

namespace AppointMe.Api.Options;

// Когда запрос считается медленным
public class RequestTimingOptions
{
    public const string SectionName = "RequestTiming";

    [Range(1, 60000)]
    public int SlowThresholdMs { get; set; } = 500;
}
