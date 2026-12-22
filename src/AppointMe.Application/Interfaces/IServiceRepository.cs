
namespace AppointMe.Application.Interfaces
{
    public interface IServiceRepository
    {
        Task<List<ServiceResponse>> GetAllByBusinessAsync(Guid businessId);

        Task<Service?> GetByIdAsync(Guid businessId, Guid serviceId);

        Task<Guid> CreateAsync(Service service);

        Task<bool> UpdateAsync(Service service);

        Task<bool> DeleteAsync(Guid businessId, Guid serviceId);
    }
}