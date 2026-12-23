using AppointMe.Application.Appointments.BookAppointment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointMe.Api.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly BookingService _booking;
    private readonly ISender _sender;
    private readonly ILogger<AppointmentsController> _logger;

    public AppointmentsController(BookingService booking, ISender sender, ILogger<AppointmentsController> logger)
    {
        _booking = booking;
        _sender = sender;
        _logger = logger;
    }

    [Authorize(Roles = Roles.Customer)]
    [HttpPost]
    public async Task<IActionResult> Create(CreateAppointmentRequest request)
    {
        var response = await _sender.Send(new BookAppointmentCommand
        {
            BusinessId = request.BusinessId,
            ServiceId = request.ServiceId,
            StartTime = request.StartTime
        });

        _logger.LogInformation("Appointment {AppointmentId} booked for business {BusinessId}, service {ServiceId} at {StartTime}",
            response.Id, response.BusinessId, response.ServiceId, response.StartTime);

        return Created($"/api/appointments/{response.Id}", response);
    }

    [Authorize]
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await _booking.CancelAsync(id);

        _logger.LogInformation("Appointment {AppointmentId} cancelled", id);

        return NoContent();
    }

    [Authorize(Roles = Roles.BusinessOwnerOrAdmin)]
    [HttpGet("/api/businesses/{businessId:guid}/appointments")]
    public async Task<IActionResult> GetBusinessDay(Guid businessId, [FromQuery] DateOnly? date)
    {
        if (date == null)
        {
            return Problem(detail: "date is required, e.g. ?date=2026-12-04", statusCode: StatusCodes.Status400BadRequest);
        }

        var list = await _booking.GetBusinessDayAsync(businessId, date.Value);
        return Ok(list);
    }

    [Authorize(Roles = Roles.BusinessOwnerOrAdmin)]
    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id)
    {
        await _booking.CompleteAsync(id);

        _logger.LogInformation("Appointment {AppointmentId} completed", id);

        return NoContent();
    }
}
