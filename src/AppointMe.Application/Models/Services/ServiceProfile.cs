using AutoMapper;

namespace AppointMe.Application.Models.Services
{
    public class ServiceProfile : Profile   // из AutoMapper
    {
        public ServiceProfile()
        {
            CreateMap<Service, ServiceResponse>();
        }
    }
}