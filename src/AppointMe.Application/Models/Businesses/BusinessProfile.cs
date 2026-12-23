using AutoMapper;

namespace AppointMe.Application.Models.Businesses
{
    public class BusinessProfile : Profile
    {
        public BusinessProfile()
        {
            CreateMap<Business, BusinessResponse>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category!.Name));

            CreateMap<Business, BusinessDetailsResponse>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category!.Name))
                .ForMember(dest => dest.Services, opt =>
                    opt.MapFrom(b => b.Services.Where(s => s.IsActive).OrderBy(s => s.Name)));
        }
    }
}