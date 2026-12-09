using AppointMe.Api.Models;
using AppointMe.Api.Models.Appointments;
using AppointMe.Api.Models.Schedule;

namespace AppointMe.Api.Data;

public interface IAppointmentRepository
{
    // Занятые отрезки бизнеса в этот день(busy)
    Task<List<TimeRange>> GetBusyRangesAsync(Guid businessId, DateOnly date);
    Task<Guid> CreateAsync(Appointment appointment);
    Task<Appointment?> GetByIdAsync(Guid id);
    Task SaveAsync();

    // Найти или подготовить новый
    Task<BusinessDay> GetOrAddDayAsync(Guid businessId, DateOnly date);
    Task<List<AppointmentResponse>> GetForCustomerAsync(Guid customerId, bool upcoming, DateTime now);
    Task<List<BusinessAppointmentResponse>> GetForBusinessDayAsync(Guid businessId, DateOnly date);
}