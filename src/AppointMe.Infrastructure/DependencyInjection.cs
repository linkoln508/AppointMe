using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AppointMe.Infrastructure.Caching;
using StackExchange.Redis;
using AppointMe.Infrastructure.Email;
using AppointMe.Infrastructure.Jobs;
using Hangfire;
using Hangfire.PostgreSql;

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

        services.AddScoped<CacheInvalidationInterceptor>();

        var connectionString = configuration.GetConnectionString("Default");
        services.AddDbContext<AppointMeDbContext>((provider, options) =>
            options.UseNpgsql(connectionString)
                   .UseSnakeCaseNamingConvention()
                   .AddInterceptors(provider.GetRequiredService<CacheInvalidationInterceptor>()));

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

        services.AddOptions<SmtpOptions>()
            .Bind(configuration.GetSection(SmtpOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddTransient<IEmailSender, SmtpEmailSender>();
        // очередь в отдельной схеме hangfire
        services.AddHangfire(config => config
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(
                options => options.UseNpgsqlConnection(connectionString),
                new PostgreSqlStorageOptions { SchemaName = "hangfire" })
            // 5 попыток вместо 10 по умолчанию; после них задача уходит в Failed
            .UseFilter(new AutomaticRetryAttribute { Attempts = 5 }));
                
        services.AddHangfireServer();

        services.AddScoped<IBackgroundJobs, HangfireBackgroundJobs>();

        services.AddScoped<ICategoryRepository, EfCategoryRepository>();
        services.AddScoped<IBusinessRepository, EfBusinessRepository>();
        services.AddScoped<IServiceRepository, EfServiceRepository>();
        services.AddScoped<IWorkingHoursRepository, EfWorkingHoursRepository>();
        services.AddScoped<IAppointmentRepository, EfAppointmentRepository>();

        return services;
    }
}
