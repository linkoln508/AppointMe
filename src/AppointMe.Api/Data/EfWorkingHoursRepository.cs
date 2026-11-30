using AppointMe.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AppointMe.Api.Data;

public class EfWorkingHoursRepository : IWorkingHoursRepository
{
    private readonly AppointMeDbContext _db;
    public EfWorkingHoursRepository(AppointMeDbContext db)
    {
        _db = db;
    }
    public async Task<IEnumerable<WorkingHours>> GetByBusinessIdAsync(Guid businessId)
    {
        return await _db.WorkingHours
            .AsNoTracking()
            .Where(day => day.BusinessId == businessId)
            .OrderBy(day => day.DayOfWeek)
            .ToListAsync();
    }

    public async Task ReplaceWeekAsync(Guid businessId, IEnumerable<WorkingHours> days)
    {
        var old = await _db.WorkingHours
            .Where(day => day.BusinessId == businessId)
            .ToListAsync();
        
        _db.WorkingHours.RemoveRange(old);
        _db.WorkingHours.AddRange(days);
        await _db.SaveChangesAsync();
    }
}