using AppointMe.Api.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using AppointMe.Api.Models.Admin;
using AutoMapper;
using AppointMe.Api.Models.Businesses;
using AppointMe.Api.Models.Common;
using AutoMapper.QueryableExtensions;

namespace AppointMe.Api.Data;

public class EfBusinessRepository : IBusinessRepository
{
    private readonly AppointMeDbContext _db;
    private readonly IMapper _mapper;

    public EfBusinessRepository(AppointMeDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<BusinessResponse>> GetAllAsync(BusinessFilter filter, int page, int pageSize)
    {
        var query = _db.Businesses.Where(b => b.IsActive);

        // каждый фильтр добавляем, только если его передали
        if (filter.CategoryId != null)
        {
            query = query.Where(b => b.CategoryId == filter.CategoryId);
        }

        if (!string.IsNullOrWhiteSpace(filter.City))
        {
            // без учёта регистра: lower(city) = lower(@city)
            var city = filter.City.Trim().ToLower();
            query = query.Where(b => b.City.ToLower() == city);
        }

        // sort уже проверен валидатором, + Id для стабильного порядка
        query = filter.Sort switch
        {
            "-name" => query.OrderByDescending(b => b.Name).ThenBy(b => b.Id),
            "newest" => query.OrderByDescending(b => b.CreatedAt).ThenBy(b => b.Id),
            _ => query.OrderBy(b => b.Name).ThenBy(b => b.Id)
        };

        return await query
            .ProjectTo<BusinessResponse>(_mapper.ConfigurationProvider)
            .ToPagedResultAsync(page, pageSize);
    }

    // города активных бизнесов без повторов
    public async Task<List<string>> GetCitiesAsync()
    {
        return await _db.Businesses
            .Where(b => b.IsActive)
            .Select(b => b.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
    }

    public async Task<Business?> GetByIdAsync(Guid id)
    {
        return await _db.Businesses
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);
    }
    public async Task<List<BusinessResponse>> GetByOwnerAsync(Guid ownerId)
    {
        return await _db.Businesses
            .Where(b => b.OwnerId == ownerId)
            .OrderBy(b => b.Name)
            .ProjectTo<BusinessResponse>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    // Бизнеса с услугами
    public async Task<BusinessDetailsResponse?> GetByIdWithServicesAsync(Guid id)
    {
        return await _db.Businesses
            .Where(b => b.Id == id)
            .ProjectTo<BusinessDetailsResponse>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<Guid> CreateAsync(Business business)
    {
        _db.Businesses.Add(business);
        await SaveAsync();
        return business.Id;
    }

    public async Task<bool> UpdateAsync(Business business)
    {
        var existing = await _db.Businesses.FindAsync(business.Id);
        if (existing == null)
        {
            return false;
        }

        existing.CategoryId = business.CategoryId;
        existing.Name = business.Name;
        existing.Description = business.Description;
        existing.City = business.City;
        existing.Address = business.Address;
        existing.Phone = business.Phone;
        await SaveAsync();
        return true;
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _db.Businesses.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _db.Businesses.Remove(existing);
        await SaveAsync();
        return true;
    }

    private async Task SaveAsync()
    {
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg)
        {
            throw pg;
        }
    }

        public async Task<PagedResult<AdminBusinessResponse>> GetAllForAdminAsync(int page, int pageSize)
    {
        var query =
            from b in _db.Businesses.AsNoTracking()
            join c in _db.Categories on b.CategoryId equals c.Id
            join u in _db.Users on b.OwnerId equals (Guid?)u.Id into owners
            from owner in owners.DefaultIfEmpty()
            orderby b.Name, b.Id
            select new AdminBusinessResponse
            {
                Id = b.Id,
                Name = b.Name,
                CategoryName = c.Name,
                City = b.City,
                IsActive = b.IsActive,
                OwnerEmail = owner != null ? owner.Email : null
            };

        return await query.ToPagedResultAsync(page, pageSize);
    }

    public async Task<bool> SetActiveAsync(Guid id, bool isActive)
    {
        var business = await _db.Businesses.FindAsync(id);
        if (business == null)
        {
            return false;
        }

        business.IsActive = isActive;
        await _db.SaveChangesAsync();
        return true;
    }
}