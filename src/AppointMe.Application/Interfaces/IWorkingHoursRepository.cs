
namespace AppointMe.Application.Interfaces;
public interface IWorkingHoursRepository
{
    Task<IEnumerable<WorkingHours>> GetByBusinessIdAsync(Guid businessId);
    Task ReplaceWeekAsync(Guid businessId, IEnumerable<WorkingHours> days);
}