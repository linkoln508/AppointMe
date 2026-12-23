using FluentAssertions;

namespace AppointMe.UnitTests;

public class AppointmentTests
{
    private static readonly DateTime Now = new DateTime(2026, 12, 3, 12, 0, 0);

    private static Appointment Make(AppointmentStatus status, DateTime start)
    {
        return new Appointment
        {
            Status = status,
            StartTime = start,
            EndTime = start.AddMinutes(30)
        };
    }

    // подтверждённая запись - отменяется
    [Fact]
    public void Cancel_ConfirmedFuture_SetsCancelled()
    {
        var appointment = Make(AppointmentStatus.Confirmed, Now.AddDays(1));

        var error = appointment.Cancel(Now);

        error.Should().BeNull();
        appointment.Status.Should().Be(AppointmentStatus.Cancelled);
        appointment.CancelledAt.Should().Be(Now);
    }

    // уже началась - нельзя
    [Fact]
    public void Cancel_PastAppointment_ReturnsError()
    {
        var appointment = Make(AppointmentStatus.Confirmed, Now.AddHours(-1));

        var error = appointment.Cancel(Now);

        error.Should().NotBeNull();
        appointment.Status.Should().Be(AppointmentStatus.Confirmed);
        appointment.CancelledAt.Should().BeNull();
    }

    // уже отменена или завершена - нельзя
    [Theory]
    [InlineData(AppointmentStatus.Cancelled)]
    [InlineData(AppointmentStatus.Completed)]
    public void Cancel_NotConfirmed_ReturnsError(AppointmentStatus status)
    {
        var appointment = Make(status, Now.AddDays(1));

        var error = appointment.Cancel(Now);

        error.Should().NotBeNull();
        appointment.Status.Should().Be(status);
    }

    // подтверждённая\уже закончилась - завершается
    [Fact]
    public void Complete_ConfirmedEnded_SetsCompleted()
    {
        var appointment = Make(AppointmentStatus.Confirmed, Now.AddHours(-2));

        var error = appointment.Complete(Now);

        error.Should().BeNull();
        appointment.Status.Should().Be(AppointmentStatus.Completed);
    }

    // ещё не закончилась - нельзя
    [Fact]
    public void Complete_NotEndedYet_ReturnsError()
    {
        var appointment = Make(AppointmentStatus.Confirmed, Now.AddMinutes(-10));

        var error = appointment.Complete(Now);

        error.Should().NotBeNull();
        appointment.Status.Should().Be(AppointmentStatus.Confirmed);
    }

    // отменённую завершить нельзя
    [Fact]
    public void Complete_Cancelled_ReturnsError()
    {
        var appointment = Make(AppointmentStatus.Cancelled, Now.AddHours(-2));

        var error = appointment.Complete(Now);

        error.Should().NotBeNull();
        appointment.Status.Should().Be(AppointmentStatus.Cancelled);
    }
}
