using AppointMe.Api.Models.Common;

namespace AppointMe.UnitTests;

public class PagedResultTests
{
    [Theory]
    [InlineData(27, 10, 3)]
    [InlineData(30, 10, 3)]
    [InlineData(0, 10, 0)]
    public void TotalPages_IsRoundedUp(int totalCount, int pageSize, int expected)
    {
        var result = new PagedResult<string> { TotalCount = totalCount, PageSize = pageSize };

        Assert.Equal(expected, result.TotalPages);
    }
}
