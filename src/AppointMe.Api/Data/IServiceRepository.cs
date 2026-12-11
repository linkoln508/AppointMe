using AppointMe.Api.Models;
using AppointMe.Api.Models.Services;

namespace AppointMe.Api.Data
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