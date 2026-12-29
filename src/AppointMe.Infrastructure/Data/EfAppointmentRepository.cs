using Microsoft.EntityFrameworkCore;

namespace AppointMe.Infrastructure.Data;

public class EfAppointmentRepository : IAppointmentRepository
{
    private readonly AppointMeDbContext _db;

    public EfAppointmentRepository(AppointMeDbContext db)
    {
        _db = db;
    }

    public async Task<List<TimeRange>> GetBusyRangesAsync(Guid businessId, DateOnly date)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);

        var rows = await _db.Appointments
            .AsNoTracking()
            .Where(a => a.BusinessId == businessId
                && a.Status != AppointmentStatus.Cancelled
                && a.StartTime >= dayStart
                && a.StartTime < dayEnd)
            .Select(a => new { a.StartTime, a.EndTime })
            .ToListAsync();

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
    }
    public async Task<Appointment?> GetByIdAsync(Guid id)
    {
        return await _db.Appointments.FindAsync(id);
    }

    public async Task SaveAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task<PagedResult<AppointmentResponse>> GetForCustomerAsync(Guid customerId, bool upcoming, DateTime now, int page, int pageSize)
    {
        var query =
            from a in _db.Appointments
            join b in _db.Businesses on a.BusinessId equals b.Id
            join s in _db.Services on a.ServiceId equals s.Id
            where a.CustomerId == customerId
            select new { a, BusinessName = b.Name, ServiceName = s.Name, s.Price };

        query = upcoming
            ? query.Where(x => x.a.StartTime >= now).OrderBy(x => x.a.StartTime).ThenBy(x => x.a.Id)
            : query.Where(x => x.a.StartTime < now).OrderByDescending(x => x.a.StartTime).ThenBy(x => x.a.Id);

        var rows = await query.AsNoTracking().ToPagedResultAsync(page, pageSize);

        var items = rows.Items.Select(x => new AppointmentResponse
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

        return new PagedResult<AppointmentResponse>
        {
            Items = items,
            Page = rows.Page,
            PageSize = rows.PageSize,
            TotalCount = rows.TotalCount
        };
    }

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

    public async Task<BusinessDay> GetOrAddDayAsync(Guid businessId, DateOnly date)
    {
        var day = await _db.BusinessDays.FirstOrDefaultAsync(bd => bd.BusinessId == businessId && bd.Date == date);

        if (day == null)
        {
            day = new BusinessDay
            {
                BusinessId = businessId,
                Date = date
            };
            _db.BusinessDays.Add(day);
        }

        return day;
    }

    public async Task<AppointmentEmailInfo?> GetEmailInfoAsync(Guid appointmentId)
    {
        // одним запросом - запись + услуга + бизнес + клиент
        var info = await (
            from a in _db.Appointments
            join s in _db.Services on a.ServiceId equals s.Id
            join b in _db.Businesses on a.BusinessId equals b.Id
            join u in _db.Users on a.CustomerId equals u.Id
            where a.Id == appointmentId
            select new AppointmentEmailInfo
            {
                AppointmentId = a.Id,
                CustomerEmail = u.Email ?? string.Empty,
                CustomerName = u.FullName,
                BusinessName = b.Name,
                City = b.City,
                Address = b.Address,
                ServiceName = s.Name,
                Price = s.Price,
                StartTime = a.StartTime
            })
            .AsNoTracking()
            .FirstOrDefaultAsync();

        return info;
    }

    public async Task<List<Appointment>> GetToAutoCompleteAsync(DateTime endedBefore, int take)
    {
        return await _db.Appointments
            .Where(a => a.Status == AppointmentStatus.Confirmed && a.EndTime < endedBefore)
            .OrderBy(a => a.EndTime)
            .Take(take)
            .ToListAsync();
    }
}
