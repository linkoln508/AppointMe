using System.ComponentModel.DataAnnotations;

namespace AppointMe.Api.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jwt:Key is missing. Set it in User Secrets: dotnet user-secrets set \"Jwt:Key\" \"<at least 32 characters>\"")]
    [MinLength(32, ErrorMessage = "Jwt:Key must be at least 32 characters.")]
    public string Key { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int LifetimeMinutes { get; set; } = 60;
}
