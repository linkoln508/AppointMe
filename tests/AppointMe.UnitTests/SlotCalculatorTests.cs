using AppointMe.Api.Models.Schedule;
using FluentAssertions;

namespace AppointMe.UnitTests;

public class SlotCalculatorTests
{
    [Fact] // Выходной день → свободных слотов нет вообще (пустой список)
    public void GetAvailableSlots_ClosedDay_ReturnsEmpty()
    {
        var day = new WorkingDayDto { DayOfWeek = DayOfWeek.Sunday, IsClosed = true };

        var slots = SlotCalculator.GetAvailableSlots(
            day,
            30,
            new List<TimeRange>(),
            new DateTime(2026, 11, 29, 8, 0, 0),
            new DateOnly(2026, 11, 29));

        slots.Should().BeEmpty();
    }

    [Fact] // День 09:00–12:00, услуга 60 минут. День режется кусками по длительности услуги, начиная с открытия
    public void GetAvailableSlots_NineToTwelve_HourService_ReturnsThreeSlots()
    {
        var day = new WorkingDayDto
        {
            DayOfWeek = DayOfWeek.Monday,
            IsClosed = false,
            OpenTime = new TimeOnly(9, 0),
            CloseTime = new TimeOnly(12, 0)
        };

        var slots = SlotCalculator.GetAvailableSlots(
            day, 60, new List<TimeRange>(),
            new DateTime(2026, 11, 30, 7, 0, 0),
            new DateOnly(2026, 11, 30));

        slots.Should().Equal(new TimeOnly(9, 0), new TimeOnly(10, 0), new TimeOnly(11, 0));
    }

    [Fact] // Услуга 45 минут. Слот, который вылезает за закрытие, не попадает в список
    public void GetAvailableSlots_FortyFiveMinService_LastSlotFitsBeforeClose()
    {
        var day = new WorkingDayDto
        {
            DayOfWeek = DayOfWeek.Monday,
            IsClosed = false,
            OpenTime = new TimeOnly(9, 0),
            CloseTime = new TimeOnly(11, 0)
        };

        var slots = SlotCalculator.GetAvailableSlots(
            day, 45, new List<TimeRange>(),
            new DateTime(2026, 11, 30, 7, 0, 0),
            new DateOnly(2026, 11, 30));

        slots.Should().Equal(new TimeOnly(9, 0), new TimeOnly(9, 45));
    }

    [Fact] // Перерыв ЧАс, услуга 60 минут. Слот на перерыве выбрасывается, слоты, которые только касаются перерыва - остаются
    public void GetAvailableSlots_WithBreak_SkipsSlotsOnBreak()
    {
        var day = new WorkingDayDto
        {
            DayOfWeek = DayOfWeek.Monday,
            IsClosed = false,
            OpenTime = new TimeOnly(9, 0),
            CloseTime = new TimeOnly(12, 0),
            BreakStart = new TimeOnly(10, 0),
            BreakEnd = new TimeOnly(11, 0)
        };

        var slots = SlotCalculator.GetAvailableSlots(
            day, 60, new List<TimeRange>(),
            new DateTime(2026, 11, 30, 7, 0, 0),
            new DateOnly(2026, 11, 30));

        slots.Should().Equal(new TimeOnly(9, 0), new TimeOnly(11, 0));
    }

// слот занятый чужой записью, выбрасывается. Соседние слоты, которые касаются записи, остаются.
[Fact]
public void GetAvailableSlots_ExistingAppointment_RemovesOnlyThatSlot()
{
    var day = new WorkingDayDto
    {
        DayOfWeek = DayOfWeek.Monday,
        IsClosed = false,
        OpenTime = new TimeOnly(9, 0),
        CloseTime = new TimeOnly(11, 0)
    };

    var busy = new List<TimeRange>
    {
        new TimeRange { Start = new TimeOnly(10, 0), End = new TimeOnly(10, 30) }
    };

    var slots = SlotCalculator.GetAvailableSlots(
        day, 30, busy,
        new DateTime(2026, 11, 30, 7, 0, 0),
        new DateOnly(2026, 11, 30));

    slots.Should().Equal(new TimeOnly(9, 0), new TimeOnly(9, 30), new TimeOnly(10, 30));
}

//  Ззапись кончается ровно в начале слота - этот слот не блокирует
[Fact]
public void GetAvailableSlots_TouchingAppointment_DoesNotBlockSlot()
{
    var day = new WorkingDayDto
    {
        DayOfWeek = DayOfWeek.Monday,
        IsClosed = false,
        OpenTime = new TimeOnly(9, 0),
        CloseTime = new TimeOnly(10, 0)
    };

    var busy = new List<TimeRange>
    {
        new TimeRange { Start = new TimeOnly(9, 0), End = new TimeOnly(9, 30) }
    };

    var slots = SlotCalculator.GetAvailableSlots(
        day, 30, busy,
        new DateTime(2026, 11, 30, 7, 0, 0),
        new DateOnly(2026, 11, 30));

    slots.Should().Equal(new TimeOnly(9, 30));
}

// Cлоты, которые уже начались или прошли, не показываются.
[Fact]
public void GetAvailableSlots_Today_PastSlotsExcluded()
{
    var day = new WorkingDayDto
    {
        DayOfWeek = DayOfWeek.Monday,
        IsClosed = false,
        OpenTime = new TimeOnly(9, 0),
        CloseTime = new TimeOnly(12, 0)
    };

    var slots = SlotCalculator.GetAvailableSlots(
        day, 60, new List<TimeRange>(),
        new DateTime(2026, 11, 30, 10, 15, 0),
        new DateOnly(2026, 11, 30));

    slots.Should().Equal(new TimeOnly(11, 0));
}
}