using AppointMe.Api.Data;
using AppointMe.Api.Models.Schedule;
using AppointMe.Api.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AppointMe.Api.Controllers;

[ApiController]
[Route("api/businesses/{businessId:guid}/services/{serviceId:guid}/slots")]
public class SlotsController : ControllerBase
{
    private readonly IBusinessRepository _businesses;
    private readonly IServiceRepository _services;
    private readonly IWorkingHoursRepository _workingHours;
    private readonly IAppointmentRepository _appointments;
    private readonly BookingOptions _booking;

    public SlotsController(IBusinessRepository businesses, IServiceRepository services,IWorkingHoursRepository workingHours,IAppointmentRepository appointments, IOptions<BookingOptions> booking)
    {
        _businesses = businesses;
        _services = services;
        _workingHours = workingHours;
        _appointments = appointments;
        _booking = booking.Value;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Get(Guid businessId, Guid serviceId, [FromQuery] DateOnly? date)
    {
        if (date == null)
        {
            return Problem(detail: "date is required, e.g. ?date=2026-12-04", statusCode: StatusCodes.Status400BadRequest);
        }

        var today = DateOnly.FromDateTime(DateTime.Now);
        if (date < today)
        {
            return Problem(detail: "date is in the past", statusCode: StatusCodes.Status400BadRequest);
        }
        if (date > today.AddDays(_booking.MaxDaysAhead))
        {
            return Problem(detail: $"date can be at most {_booking.MaxDaysAhead} days ahead", statusCode: StatusCodes.Status400BadRequest);
        }

        var business = await _businesses.GetByIdAsync(businessId);
        if (business == null || !business.IsActive)
        {
            return NotFound();
        }

        var service = await _services.GetByIdAsync(businessId, serviceId);
        if (service == null || !service.IsActive)
        {
            return NotFound();
        }

        var week = await _workingHours.GetByBusinessIdAsync(businessId);
        var day = WorkingDayDto.ForDay(week, date.Value.DayOfWeek);
        var busy = await _appointments.GetBusyRangesAsync(businessId, date.Value);

        var slots = SlotCalculator.GetAvailableSlots(
            day, service.DurationMinutes, busy, DateTime.Now, date.Value);

        return Ok(new SlotsResponse
        {
            Date = date.Value,
            ServiceId = serviceId,
            DurationMinutes = service.DurationMinutes,
            Slots = slots.Select(t => t.ToString("HH:mm")).ToList()
        });
    }
}
