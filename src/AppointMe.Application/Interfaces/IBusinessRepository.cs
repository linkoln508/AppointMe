
namespace AppointMe.Application.Interfaces
{
    public interface IBusinessRepository
    {
        Task<PagedResult<BusinessResponse>> GetAllAsync(BusinessFilter filter, int page, int pageSize);

        Task<List<string>> GetCitiesAsync();

        Task<Business?> GetByIdAsync(Guid id);

        Task<List<BusinessResponse>> GetByOwnerAsync(Guid ownerId);

        Task<Guid> CreateAsync(Business business);

        Task<bool> UpdateAsync(Business business);

        Task<bool> DeleteAsync(Guid id);

        Task<BusinessDetailsResponse?> GetByIdWithServicesAsync(Guid id);

        Task<PagedResult<AdminBusinessResponse>> GetAllForAdminAsync(int page, int pageSize);

        Task<bool> SetActiveAsync(Guid id, bool isActive);
    }
}