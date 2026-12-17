using System.ComponentModel.DataAnnotations;

namespace AppointMe.Api.Options;

public class AppOptions
{
    public const string SectionName = "App";

    [Required]
    public string Name { get; set; } = string.Empty;
}
