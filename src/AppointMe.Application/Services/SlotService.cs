using Microsoft.Extensions.Options;

namespace AppointMe.Application.Services;

// свободные окошки на дату
public class SlotService
{
    private readonly IBusinessRepository _businesses;
    private readonly IServiceRepository _services;
    private readonly IWorkingHoursRepository _workingHours;
    private readonly IAppointmentRepository _appointments;
    private readonly BookingOptions _booking;
    private readonly TimeProvider _time;

    public SlotService(
        IBusinessRepository businesses,
        IServiceRepository services,
        IWorkingHoursRepository workingHours,
        IAppointmentRepository appointments,
        IOptions<BookingOptions> booking,
        TimeProvider time)
    {
        _businesses = businesses;
        _services = services;
        _workingHours = workingHours;
        _appointments = appointments;
        _booking = booking.Value;
        _time = time;
    }

    public async Task<SlotsResponse> GetSlotsAsync(Guid businessId, Guid serviceId, DateOnly date)
    {
        var now = _time.GetLocalNow().DateTime;
        var today = DateOnly.FromDateTime(now);

        if (date < today)
        {
            throw new BadRequestException("date is in the past");
        }

        if (date > today.AddDays(_booking.MaxDaysAhead))
        {
            throw new BadRequestException($"date can be at most {_booking.MaxDaysAhead} days ahead");
        }

        var business = await _businesses.GetByIdAsync(businessId);
        if (business == null || !business.IsActive)
        {
            throw new NotFoundException("Business not found.");
        }

        var service = await _services.GetByIdAsync(businessId, serviceId);
        if (service == null || !service.IsActive)
        {
            throw new NotFoundException("Service not found.");
        }

        var week = await _workingHours.GetByBusinessIdAsync(businessId);
        var day = WorkingHours.ForDay(week, date.DayOfWeek);
        var busy = await _appointments.GetBusyRangesAsync(businessId, date);

        var slots = SlotCalculator.GetAvailableSlots(day, service.DurationMinutes, busy, now, date);

        return new SlotsResponse
        {
            Date = date,
            ServiceId = serviceId,
            DurationMinutes = service.DurationMinutes,
            Slots = slots.Select(t => t.ToString("HH:mm")).ToList()
        };
    }
}
