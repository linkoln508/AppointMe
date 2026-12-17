using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AppointMe.Api.Auth;
using AppointMe.Api.Data;
using AppointMe.Api.Exceptions;
using AppointMe.Api.Models;
using AppointMe.Api.Models.Appointments;
using AppointMe.Api.Models.Schedule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointMe.Api.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentRepository _appointments;
    private readonly IBusinessRepository _businesses;
    private readonly IServiceRepository _services;
    private readonly IWorkingHoursRepository _workingHours;
    private readonly IAuthorizationService _authorization;
    private readonly ILogger<AppointmentsController> _logger;

    public AppointmentsController(
        IAppointmentRepository appointments,
        IBusinessRepository businesses,
        IServiceRepository services,
        IWorkingHoursRepository workingHours,
        IAuthorizationService authorization,
        ILogger<AppointmentsController> logger)
    {
        _appointments = appointments;
        _businesses = businesses;
        _services = services;
        _workingHours = workingHours;
        _authorization = authorization;
        _logger = logger;
    }

    [Authorize(Roles = Roles.Customer)]
    [HttpPost]
    public async Task<IActionResult> Create(CreateAppointmentRequest request)
    {
        // время от клиента, местное время бизнеса, без часового пояса
        var startTime = DateTime.SpecifyKind(request.StartTime, DateTimeKind.Unspecified);

        var business = await _businesses.GetByIdAsync(request.BusinessId);
        if (business == null || !business.IsActive)
        {
            throw new NotFoundException("Business not found.");
        }

        var service = await _services.GetByIdAsync(request.BusinessId, request.ServiceId);
        if (service == null || !service.IsActive)
        {
            throw new NotFoundException("Service not found.");
        }

        // Расписание на этот день недели (нет строки-выходной)
        var date = DateOnly.FromDateTime(startTime);
        var businessDay = await _appointments.GetOrAddDayAsync(request.BusinessId, date);
        var week = await _workingHours.GetByBusinessIdAsync(request.BusinessId);
        var day = WorkingDayDto.ForDay(week, date.DayOfWeek);

        // Занятое время
        var busy = await _appointments.GetBusyRangesAsync(request.BusinessId, date);

        // Время начала среди свободных слотов
        var slots = SlotCalculator.GetAvailableSlots(
            day, service.DurationMinutes, busy, DateTime.Now, date);

        if (!slots.Contains(TimeOnly.FromDateTime(startTime)))
        {
            throw new ConflictException("Slot is not available.");
        }

        var appointment = new Appointment
        {
            BusinessId = request.BusinessId,
            ServiceId = request.ServiceId,
            CustomerId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!),
            StartTime = startTime,
            EndTime = startTime.AddMinutes(service.DurationMinutes),
            Status = AppointmentStatus.Confirmed,
            CreatedAt = DateTime.Now
        };

        businessDay.AppointmentsCount++;

        // конфликт версии дня -> 409 в GlobalExceptionHandler
        var id = await _appointments.CreateAsync(appointment);

        _logger.LogInformation("Appointment {AppointmentId} booked for business {BusinessId}, service {ServiceId} at {StartTime}",
            id, business.Id, service.Id, appointment.StartTime);

        var response = new AppointmentResponse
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

        return Created($"/api/appointments/{id}", response);
    }
    [Authorize]
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        
        var appointment = await _appointments.GetByIdAsync(id);
        if (appointment == null)
        {
            throw new NotFoundException("Appointment not found.");
        }

        // отменить может клиент этой записи, владелец бизнеса или админ
        var userId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
        if (appointment.CustomerId != userId)
        {
            var business = await _businesses.GetByIdAsync(appointment.BusinessId);
            if (business == null)
            {
                throw new NotFoundException("Business not found.");
            }

            var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");
            if (!result.Succeeded)
            {
                throw new ForbiddenException("You can't cancel this appointment.");
            }
        }

        var date = DateOnly.FromDateTime(appointment.StartTime);
        var businessDay = await _appointments.GetOrAddDayAsync(appointment.BusinessId, date);

        var error = appointment.Cancel(DateTime.Now);
        if (error != null)
        {
            throw new ConflictException(error);
        }
        businessDay.AppointmentsCount--;

        // конфликт версии дня -> 409 в GlobalExceptionHandler
        await _appointments.SaveAsync();

        _logger.LogInformation("Appointment {AppointmentId} cancelled", appointment.Id);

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

        var business = await _businesses.GetByIdAsync(businessId);
        if (business == null)
        {
            throw new NotFoundException("Business not found.");
        }

        var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");
        if (!result.Succeeded)
        {
            throw new ForbiddenException("You don't have access to this business.");
        }

        var list = await _appointments.GetForBusinessDayAsync(businessId, date.Value);
        return Ok(list);
    }

    [Authorize(Roles = Roles.BusinessOwnerOrAdmin)]
    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id)
    {
        var appointment = await _appointments.GetByIdAsync(id);
        if (appointment == null)
        {
            throw new NotFoundException("Appointment not found.");
        }

        var business = await _businesses.GetByIdAsync(appointment.BusinessId);
        if (business == null)
        {
            throw new NotFoundException("Business not found.");
        }

        var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");
        if (!result.Succeeded)
        {
            throw new ForbiddenException("You don't have access to this business.");
        }

        var error = appointment.Complete(DateTime.Now);
        if (error != null)
        {
            throw new ConflictException(error);
        }

        await _appointments.SaveAsync();

        _logger.LogInformation("Appointment {AppointmentId} completed", appointment.Id);

        return NoContent();
    }
}
