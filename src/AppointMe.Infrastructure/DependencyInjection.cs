using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AppointMe.Infrastructure.Caching;
using StackExchange.Redis;

namespace AppointMe.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
                services.AddStackExchangeRedisCache(options =>
        {
            var redis = ConfigurationOptions.Parse(configuration.GetConnectionString("Redis") ?? "localhost:6379");
            redis.AbortOnConnectFail = false;
            redis.ConnectTimeout = 1000;
            redis.SyncTimeout = 1000;
            redis.AsyncTimeout = 1000;
            options.ConfigurationOptions = redis;
            options.InstanceName = "appointme:";
        });

        services.AddSingleton<ICacheService, RedisCacheService>();

        var connectionString = configuration.GetConnectionString("Default");
        services.AddDbContext<AppointMeDbContext>(options =>
            options.UseNpgsql(connectionString)
                   .UseSnakeCaseNamingConvention());

        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireLowercase = false;
            options.User.RequireUniqueEmail = true;
        })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppointMeDbContext>();

        services.AddOptions<SeedOptions>()
            .Bind(configuration.GetSection(SeedOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddScoped<ICategoryRepository, EfCategoryRepository>();
        services.AddScoped<IBusinessRepository, EfBusinessRepository>();
        services.AddScoped<IServiceRepository, EfServiceRepository>();
        services.AddScoped<IWorkingHoursRepository, EfWorkingHoursRepository>();
        services.AddScoped<IAppointmentRepository, EfAppointmentRepository>();

        return services;
    }
}
