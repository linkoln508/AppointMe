namespace AppointMe.Application.Models.Businesses;

public class BusinessFilter
{
    public static readonly string[] AllowedSorts = ["name", "-name", "newest"];

    public string? City { get; set; }

    public int? CategoryId { get; set; }

    public string Sort { get; set; } = "name";
}
