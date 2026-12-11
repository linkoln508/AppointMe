using AutoMapper;

namespace AppointMe.Api.Models.Categories
{
    // Маппинг правила
    public class CategoryProfile : Profile
    {
        public CategoryProfile()
        {
            // Совпадают по именам
            CreateMap<Category, CategoryResponse>();
        }
    }
}