using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;

namespace AppointMe.IntegrationTests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17")
    .Build();

    // База + миграции
    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    // Удалить контейнер
    async Task IAsyncLifetime.DisposeAsync()
    {
        await _postgres.DisposeAsync();
        await base.DisposeAsync();
    }

    // Тестовая база доступ
    public AppointMeDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppointMeDbContext>()
            .UseNpgsql(_postgres.GetConnectionString())
            .UseSnakeCaseNamingConvention()
            .Options;
        return new AppointMeDbContext(options);
    }

    // Подменное подключение к базе
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Default", _postgres.GetConnectionString());

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppointMeDbContext>>();
            services.RemoveAll(typeof(IDbContextOptionsConfiguration<AppointMeDbContext>));
            services.AddDbContext<AppointMeDbContext>(options => options
                .UseNpgsql(_postgres.GetConnectionString())
                .UseSnakeCaseNamingConvention());

            services.RemoveAll<IBackgroundJobs>();
            services.AddSingleton<IBackgroundJobs, FakeBackgroundJobs>();
        });
    }

    public HttpClient CreateHttpsClient()
    {
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
    }
}

// чтобы контейнер не поднимался заново для каждого теста
[CollectionDefinition("api")]
public class ApiCollection : ICollectionFixture<ApiFactory> { }