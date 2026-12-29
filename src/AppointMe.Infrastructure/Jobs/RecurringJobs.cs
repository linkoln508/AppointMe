using AppointMe.Application.Jobs;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AppointMe.Infrastructure.Jobs;

public static class RecurringJobs
{
    public const string AutoCompleteId = "auto-complete-appointments";

    public static void RegisterRecurringJobs(this IServiceProvider services, IConfiguration configuration)
    {
        var manager = services.GetRequiredService<IRecurringJobManager>();

        var cron = configuration["Jobs:AutoCompleteCron"] ?? "*/15 * * * *";

        manager.AddOrUpdate<AutoCompleteAppointmentsJob>(AutoCompleteId, job => job.RunAsync(), cron);
    }
}