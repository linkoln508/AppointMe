using AppointMe.Api.Models;
using AppointMe.Api.Models.Schedule;
using Microsoft.EntityFrameworkCore;

namespace AppointMe.Api.Data;

public class EfAppointmentRepository : IAppointmentRepository
{
    private readonly AppointMeDbContext _db;

    public EfAppointmentRepository(AppointMeDbContext db)
    {
        _db = db;
    }

    // Занятые отрезки бизнеса в один день (отменённые записи не считаются).
    public async Task<List<TimeRange>> GetBusyRangesAsync(Guid businessId, DateOnly date)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue); // начало дня, например 2026-12-03 00:00
        var dayEnd = dayStart.AddDays(1);                  // начало следующего дня, 2026-12-04 00:00

        // один запрос, фильтр в базе: только этот бизнес, только этот день, без отменённых
        var rows = await _db.Appointments
            .AsNoTracking()
            .Where(a => a.BusinessId == businessId
                && a.Status != AppointmentStatus.Cancelled
                && a.StartTime >= dayStart
                && a.StartTime < dayEnd)
            .Select(a => new { a.StartTime, a.EndTime })
            .ToListAsync();

        // уже в памяти: из даты+времени берём только время, как нужно калькулятору
        return rows
            .Select(r => new TimeRange
            {
                Start = TimeOnly.FromDateTime(r.StartTime),
                End = TimeOnly.FromDateTime(r.EndTime)
            })
            .ToList();
    }

    public async Task<Guid> CreateAsync(Appointment appointment)
    {
        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();
        return appointment.Id;
    }    // без AsNoTracking: запись потом меняем и сохраняем
    public async Task<Appointment?> GetByIdAsync(Guid id)
    {
        return await _db.Appointments.FindAsync(id);
    }

    public async Task SaveAsync()
    {
        await _db.SaveChangesAsync();
    }
}
