using FluentValidation;
using AppointMe.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AppointMe.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(DependencyInjection));

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        // бизнес логика
        services.AddScoped<BookingService>();
        services.AddScoped<SlotService>();
        services.AddScoped<CatalogService>();

        return services;
    }
}
