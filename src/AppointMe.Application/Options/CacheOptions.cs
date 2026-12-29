using System.ComponentModel.DataAnnotations;

namespace AppointMe.Application.Options;

public class CacheOptions
{
    public const string SectionName = "Cache";

    [Range(1, 1440)]
    public int BusinessDetailsMinutes { get; set; } = 10;

    [Range(1, 1440)]
    public int CategoriesMinutes { get; set; } = 60;

    [Range(1, 1440)]
    public int CitiesMinutes { get; set; } = 10;
}