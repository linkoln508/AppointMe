namespace AppointMe.Api.Models.Common;

// страница списка + данные о страницах
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new List<T>();

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}