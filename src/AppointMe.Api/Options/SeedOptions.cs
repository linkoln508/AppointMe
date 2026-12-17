using System.ComponentModel.DataAnnotations;

namespace AppointMe.Api.Options;

public class SeedOptions
{
    public const string SectionName = "Seed";

    [EmailAddress]
    public string? AdminEmail { get; set; }

    public string? AdminPassword { get; set; }
}
