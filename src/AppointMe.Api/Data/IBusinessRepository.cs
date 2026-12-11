using AppointMe.Api.Models;
using AppointMe.Api.Models.Admin;
using AppointMe.Api.Models.Businesses;

namespace AppointMe.Api.Data
{
    public interface IBusinessRepository
    {
        Task<List<BusinessResponse>> GetAllAsync();

        Task<Business?> GetByIdAsync(Guid id);

        Task<List<BusinessResponse>> GetByOwnerAsync(Guid ownerId);

        Task<Guid> CreateAsync(Business business);

        Task<bool> UpdateAsync(Business business);

        Task<bool> DeleteAsync(Guid id);

        Task<BusinessDetailsResponse?> GetByIdWithServicesAsync(Guid id);

        Task<List<AdminBusinessResponse>> GetAllForAdminAsync();

        Task<bool> SetActiveAsync(Guid id, bool isActive);
    }
}