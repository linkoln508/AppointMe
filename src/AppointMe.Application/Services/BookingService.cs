namespace AppointMe.Application.Services;

// логика записи: создать, отменить, завершить, записи салона на день
public class BookingService
{
    private readonly IAppointmentRepository _appointments;
    private readonly IBusinessRepository _businesses;
    private readonly IServiceRepository _services;
    private readonly IWorkingHoursRepository _workingHours;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _time;

    public BookingService(
        IAppointmentRepository appointments,
        IBusinessRepository businesses,
        IServiceRepository services,
        IWorkingHoursRepository workingHours,
        ICurrentUser currentUser,
        TimeProvider time)
    {
        _appointments = appointments;
        _businesses = businesses;
        _services = services;
        _workingHours = workingHours;
        _currentUser = currentUser;
        _time = time;
    }

    // локальное время, как раньше DateTime.Now
    private DateTime Now => _time.GetLocalNow().DateTime;

    public async Task<AppointmentResponse> CreateAsync(CreateAppointmentRequest request)
    {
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

        // строка дня - защита от двойной записи (xmin)
        var date = DateOnly.FromDateTime(startTime);
        var businessDay = await _appointments.GetOrAddDayAsync(request.BusinessId, date);
        var week = await _workingHours.GetByBusinessIdAsync(request.BusinessId);
        var day = WorkingHours.ForDay(week, date.DayOfWeek);
        var busy = await _appointments.GetBusyRangesAsync(request.BusinessId, date);

        var slots = SlotCalculator.GetAvailableSlots(day, service.DurationMinutes, busy, Now, date);

        if (!slots.Contains(TimeOnly.FromDateTime(startTime)))
        {
            throw new ConflictException("Slot is not available.");
        }

        var appointment = new Appointment
        {
            BusinessId = request.BusinessId,
            ServiceId = request.ServiceId,
            CustomerId = _currentUser.UserId,
            StartTime = startTime,
            EndTime = startTime.AddMinutes(service.DurationMinutes),
            Status = AppointmentStatus.Confirmed,
            CreatedAt = Now
        };

        businessDay.AppointmentsCount++;

        var id = await _appointments.CreateAsync(appointment);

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

    public async Task CancelAsync(Guid id)
    {
        var appointment = await _appointments.GetByIdAsync(id);
        if (appointment == null)
        {
            throw new NotFoundException("Appointment not found.");
        }

        // отменить может клиент этой записи, владелец бизнеса или админ
        if (appointment.CustomerId != _currentUser.UserId)
        {
            await EnsureOwnerOrAdminAsync(appointment.BusinessId, "You can't cancel this appointment.");
        }

        var date = DateOnly.FromDateTime(appointment.StartTime);
        var businessDay = await _appointments.GetOrAddDayAsync(appointment.BusinessId, date);

        var error = appointment.Cancel(Now);
        if (error != null)
        {
            throw new ConflictException(error);
        }

        businessDay.AppointmentsCount--;

        await _appointments.SaveAsync();
    }

    public async Task CompleteAsync(Guid id)
    {
        var appointment = await _appointments.GetByIdAsync(id);
        if (appointment == null)
        {
            throw new NotFoundException("Appointment not found.");
        }

        await EnsureOwnerOrAdminAsync(appointment.BusinessId, "You don't have access to this business.");

        var error = appointment.Complete(Now);
        if (error != null)
        {
            throw new ConflictException(error);
        }

        await _appointments.SaveAsync();
    }

    public async Task<List<BusinessAppointmentResponse>> GetBusinessDayAsync(Guid businessId, DateOnly date)
    {
        await EnsureOwnerOrAdminAsync(businessId, "You don't have access to this business.");

        return await _appointments.GetForBusinessDayAsync(businessId, date);
    }

    // та же проверка, что в BusinessOwnerHandler: админ или владелец
    private async Task EnsureOwnerOrAdminAsync(Guid businessId, string message)
    {
        var business = await _businesses.GetByIdAsync(businessId);
        if (business == null)
        {
            throw new NotFoundException("Business not found.");
        }

        if (!_currentUser.IsInRole(Roles.Admin) && business.OwnerId != _currentUser.UserId)
        {
            throw new ForbiddenException(message);
        }
    }
}
