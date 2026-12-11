using AppointMe.Api.Models.Businesses;
using AutoMapper;

namespace AppointMe.UnitTests;

public class MappingTests
{
    [Fact]
    public void AutoMapperConfiguration_IsValid()
    {
        // все профили из проекта
        var config = new MapperConfiguration(cfg =>
            cfg.AddMaps(typeof(BusinessProfile).Assembly));

        // если у поля DTO нет источника
        config.AssertConfigurationIsValid();
    }
}