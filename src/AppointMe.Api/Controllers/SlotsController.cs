using AppointMe.Api.Data;
using AppointMe.Api.Models.Schedule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointMe.Api.Controllers;

[ApiController]
[Route("api/businesses/{businessId:guid}/services/{serviceId:guid}/slots")]
public class SlotsController : ControllerBase
{
    private const int MaxDaysAhead = 60;

    private readonly IBusinessRepository _businesses;
    private readonly IServiceRepository _services;
    private readonly IWorkingHoursRepository _workingHours;
    private readonly IAppointmentRepository _appointments;

    public SlotsController(IBusinessRepository businesses, IServiceRepository services,IWorkingHoursRepository workingHours,IAppointmentRepository appointments)
    {
        _businesses = businesses;
        _services = services;
        _workingHours = workingHours;
        _appointments = appointments;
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
        if (date > today.AddDays(MaxDaysAhead))
        {
            return Problem(detail: $"date can be at most {MaxDaysAhead} days ahead", statusCode: StatusCodes.Status400BadRequest);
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
