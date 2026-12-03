using AppointMe.Api.Models;
using AppointMe.Api.Models.Schedule;

namespace AppointMe.Api.Data;

public interface IAppointmentRepository
{
    // Занятые отрезки бизнеса в этот день(busy)
    Task<List<TimeRange>> GetBusyRangesAsync(Guid businessId, DateOnly date);
    Task<Guid> CreateAsync(Appointment appointment);    Task<Appointment?> GetByIdAsync(Guid id);
    Task SaveAsync();
}