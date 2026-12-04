using AppointMe.Api.Models;
using AppointMe.Api.Models.Appointments;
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

    // мои записи: upcoming — будущие по возрастанию, иначе прошедшие по убыванию
    public async Task<List<AppointmentResponse>> GetForCustomerAsync(Guid customerId, bool upcoming, DateTime now)
    {
        var query =
            from a in _db.Appointments
            join b in _db.Businesses on a.BusinessId equals b.Id
            join s in _db.Services on a.ServiceId equals s.Id
            where a.CustomerId == customerId
            select new { a, BusinessName = b.Name, ServiceName = s.Name, s.Price };

        query = upcoming
            ? query.Where(x => x.a.StartTime >= now).OrderBy(x => x.a.StartTime)
            : query.Where(x => x.a.StartTime < now).OrderByDescending(x => x.a.StartTime);

        var rows = await query.AsNoTracking().ToListAsync();

        return rows.Select(x => new AppointmentResponse
        {
            Id = x.a.Id,
            BusinessId = x.a.BusinessId,
            BusinessName = x.BusinessName,
            ServiceId = x.a.ServiceId,
            ServiceName = x.ServiceName,
            Price = x.Price,
            StartTime = x.a.StartTime,
            EndTime = x.a.EndTime,
            Status = x.a.Status.ToString()
        }).ToList();
    }

    // расписание дня бизнеса с клиентами, по времени
    public async Task<List<BusinessAppointmentResponse>> GetForBusinessDayAsync(Guid businessId, DateOnly date)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);

        var rows = await (
            from a in _db.Appointments
            join s in _db.Services on a.ServiceId equals s.Id
            join u in _db.Users on a.CustomerId equals u.Id
            where a.BusinessId == businessId
                && a.StartTime >= dayStart
                && a.StartTime < dayEnd
            orderby a.StartTime
            select new { a, ServiceName = s.Name, s.Price, u.FullName, u.Email })
            .AsNoTracking()
            .ToListAsync();

        return rows.Select(x => new BusinessAppointmentResponse
        {
            Id = x.a.Id,
            ServiceName = x.ServiceName,
            Price = x.Price,
            CustomerName = x.FullName,
            CustomerEmail = x.Email ?? string.Empty,
            StartTime = x.a.StartTime,
            EndTime = x.a.EndTime,
            Status = x.a.Status.ToString()
        }).ToList();
    }
}
