using AppointMe.Api.Models.Schedule;
using FluentAssertions;

namespace AppointMe.UnitTests;

public class TimeRangeTests
{
    [Theory]  // запускается несколько раз с разными данными
    [InlineData("10:00", "10:30", "10:15", "10:45", true)]
    [InlineData("10:00", "10:30", "10:30", "11:00", false)]
    [InlineData("10:00", "10:30", "11:00", "11:30", false)]
    public void Overlaps_TwoRanges_ReturnsExpected(
        string aStart, string aEnd, string bStart, string bEnd, bool expected)
    {
        var a = new TimeRange { Start = TimeOnly.Parse(aStart), End = TimeOnly.Parse(aEnd) };
        var b = new TimeRange { Start = TimeOnly.Parse(bStart), End = TimeOnly.Parse(bEnd) };

        var result = a.Overlaps(b);

        result.Should().Be(expected);
    }
}