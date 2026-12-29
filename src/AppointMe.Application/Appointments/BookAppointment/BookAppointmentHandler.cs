using MediatR;
using Microsoft.Extensions.Options;

namespace AppointMe.Application.Appointments.BookAppointment;

public class BookAppointmentHandler : IRequestHandler<BookAppointmentCommand, AppointmentResponse>
{
    private readonly IAppointmentRepository _appointments;
    private readonly IBusinessRepository _businesses;
    private readonly IServiceRepository _services;
    private readonly IWorkingHoursRepository _workingHours;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _time;
    private readonly IBackgroundJobs _jobs;
    private readonly ReminderOptions _reminders;
    
    public BookAppointmentHandler(
        IAppointmentRepository appointments,
        IBusinessRepository businesses,
        IServiceRepository services,
        IWorkingHoursRepository workingHours,
        ICurrentUser currentUser,
        TimeProvider time,
        IBackgroundJobs jobs,
        IOptions<ReminderOptions> reminders)
    {
        _appointments = appointments;
        _businesses = businesses;
        _services = services;
        _workingHours = workingHours;
        _currentUser = currentUser;
        _time = time;
        _jobs = jobs;
        _reminders = reminders.Value;
    }

    public async Task<AppointmentResponse> Handle(BookAppointmentCommand command, CancellationToken cancellationToken)
    {
        var now = _time.GetLocalNow().DateTime;
        var startTime = DateTime.SpecifyKind(command.StartTime, DateTimeKind.Unspecified);

        var business = await _businesses.GetByIdAsync(command.BusinessId);
        if (business == null || !business.IsActive)
        {
            throw new NotFoundException("Business not found.");
        }

        var service = await _services.GetByIdAsync(command.BusinessId, command.ServiceId);
        if (service == null || !service.IsActive)
        {
            throw new NotFoundException("Service not found.");
        }

        var date = DateOnly.FromDateTime(startTime);
        var businessDay = await _appointments.GetOrAddDayAsync(command.BusinessId, date);
        var week = await _workingHours.GetByBusinessIdAsync(command.BusinessId);
        var day = WorkingHours.ForDay(week, date.DayOfWeek);
        var busy = await _appointments.GetBusyRangesAsync(command.BusinessId, date);

        var slots = SlotCalculator.GetAvailableSlots(day, service.DurationMinutes, busy, now, date);

        if (!slots.Contains(TimeOnly.FromDateTime(startTime)))
        {
            throw new ConflictException("Slot is not available.");
        }

        var appointment = new Appointment
        {
            BusinessId = command.BusinessId,
            ServiceId = command.ServiceId,
            CustomerId = _currentUser.UserId,
            StartTime = startTime,
            EndTime = startTime.AddMinutes(service.DurationMinutes),
            Status = AppointmentStatus.Confirmed,
            CreatedAt = now
        };

        businessDay.AppointmentsCount++;

        var id = await _appointments.CreateAsync(appointment);
        _jobs.EnqueueConfirmationEmail(id);

        var remindAt = appointment.StartTime - _reminders.Offset;
        if (remindAt > now)
        {
            appointment.ReminderJobId = _jobs.ScheduleReminderEmail(id, remindAt - now);
            await _appointments.SaveAsync();
        }
        
        return new AppointmentResponse
        {
            Id = id,
            BusinessId = business.Id,
            BusinessName = business.Name,
            ServiceId = service.Id,
            ServiceName = service.Name,
            Price = service.Price,
            StartTime = appointment.StartTime,
            EndTime = appointment.EndTime,
            Status = appointment.Status.ToString()
        };
    }
}
