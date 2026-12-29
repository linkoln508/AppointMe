
namespace AppointMe.Application.Interfaces;

public interface IAppointmentRepository
{
    Task<List<TimeRange>> GetBusyRangesAsync(Guid businessId, DateOnly date);
    Task<Guid> CreateAsync(Appointment appointment);
    Task<Appointment?> GetByIdAsync(Guid id);
    Task SaveAsync();

    Task<BusinessDay> GetOrAddDayAsync(Guid businessId, DateOnly date);
    Task<PagedResult<AppointmentResponse>> GetForCustomerAsync(Guid customerId, bool upcoming, DateTime now, int page, int pageSize);
    Task<List<BusinessAppointmentResponse>> GetForBusinessDayAsync(Guid businessId, DateOnly date);
    Task<AppointmentEmailInfo?> GetEmailInfoAsync(Guid appointmentId);
        // подтверждённые записи, не больше take штук за раз
    Task<List<Appointment>> GetToAutoCompleteAsync(DateTime endedBefore, int take);
}