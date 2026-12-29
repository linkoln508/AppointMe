using System.ComponentModel.DataAnnotations;

namespace AppointMe.Infrastructure.Options;

public class SmtpOptions
{
    public const string SectionName = "Smtp";

    [Required]
    public string Host { get; set; } = "localhost";

    [Range(1, 65535)]
    public int Port { get; set; } = 1025;

    [Required, EmailAddress]
    public string FromEmail { get; set; } = "no-reply@appointme.local";

    public string FromName { get; set; } = "AppointMe";
}