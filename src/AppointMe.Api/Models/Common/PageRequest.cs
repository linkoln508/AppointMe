namespace AppointMe.Api.Models.Common;

public class PageRequest
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}