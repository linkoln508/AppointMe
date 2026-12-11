using AutoMapper;

namespace AppointMe.Api.Models.Services
{
    public class ServiceProfile : Profile   // из AutoMapper
    {
        public ServiceProfile()
        {
            // из Service - ServiceResponse
            CreateMap<Service, ServiceResponse>();
        }
    }
}