namespace AppointMe.Application.Services;

// логика записей: отменить, завершить, записи салона на день
public class BookingService
{
    private readonly IAppointmentRepository _appointments;
    private readonly IBusinessRepository _businesses;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _time;
    private readonly IBackgroundJobs _jobs;

    public BookingService(
        IAppointmentRepository appointments,
        IBusinessRepository businesses,
        ICurrentUser currentUser,
        TimeProvider time,
        IBackgroundJobs jobs)
    {
        _appointments = appointments;
        _businesses = businesses;
        _currentUser = currentUser;
        _time = time;
        _jobs = jobs;
    }

    // локальное время, как раньше DateTime.Now
    private DateTime Now => _time.GetLocalNow().DateTime;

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

        _jobs.EnqueueCancellationEmail(appointment.Id);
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
