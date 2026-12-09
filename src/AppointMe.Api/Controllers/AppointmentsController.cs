using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AppointMe.Api.Auth;
using AppointMe.Api.Data;
using AppointMe.Api.Models;
using AppointMe.Api.Models.Appointments;
using AppointMe.Api.Models.Schedule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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

    public AppointmentsController(
        IAppointmentRepository appointments,
        IBusinessRepository businesses,
        IServiceRepository services,
        IWorkingHoursRepository workingHours,
        IAuthorizationService authorization)
    {
        _appointments = appointments;
        _businesses = businesses;
        _services = services;
        _workingHours = workingHours;
        _authorization = authorization;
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
            return NotFound();
        }

        var service = await _services.GetByIdAsync(request.BusinessId, request.ServiceId);
        if (service == null || !service.IsActive)
        {
            return NotFound();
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
            return Conflict("Slot is not available");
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
        Guid id;
        try
        {
            id = await _appointments.CreateAsync(appointment);
        }
        // Изменили день раньше нас
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Slot is no longer available, please choose another time");
        }
        // Двое одновременно его создавали
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Conflict("Slot is no longer available, please choose another time");
        }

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
            return NotFound();
        }

        // отменить может клиент этой записи, владелец бизнеса или админ
        var userId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
        if (appointment.CustomerId != userId)
        {
            var business = await _businesses.GetByIdAsync(appointment.BusinessId);
            if (business == null)
            {
                return NotFound();
            }

            var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");
            if (!result.Succeeded)
            {
                return Forbid();
            }
        }

        var date = DateOnly.FromDateTime(appointment.StartTime);
        var businessDay = await _appointments.GetOrAddDayAsync(appointment.BusinessId, date);

        var error = appointment.Cancel(DateTime.Now);
        if (error != null)
        {
            return Conflict(error);
        }
        businessDay.AppointmentsCount--;

        try
        {
            await _appointments.SaveAsync();
        }
        // Изменили день раньше нас
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("The day was changed, please try again");
        }

        return NoContent();
    }

    [Authorize(Roles = Roles.BusinessOwnerOrAdmin)]
    [HttpGet("/api/businesses/{businessId:guid}/appointments")]
    public async Task<IActionResult> GetBusinessDay(Guid businessId, [FromQuery] DateOnly? date)
    {
        if (date == null)
        {
            return BadRequest("date is required, e.g. ?date=2026-12-04");
        }

        var business = await _businesses.GetByIdAsync(businessId);
        if (business == null)
        {
            return NotFound();
        }

        var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");
        if (!result.Succeeded)
        {
            return Forbid();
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
            return NotFound();
        }

        var business = await _businesses.GetByIdAsync(appointment.BusinessId);
        if (business == null)
        {
            return NotFound();
        }

        var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");
        if (!result.Succeeded)
        {
            return Forbid();
        }

        var error = appointment.Complete(DateTime.Now);
        if (error != null)
        {
            return Conflict(error);
        }

        await _appointments.SaveAsync();
        return NoContent();
    }
}
