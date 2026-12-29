using Microsoft.Extensions.Logging;

namespace AppointMe.Application.Jobs;

// запускается Hangfire по расписанию (каждые 15 минут), не из HTTP-запроса
public class AutoCompleteAppointmentsJob
{
    private const int BatchSize = 500;

    private static readonly TimeSpan Grace = TimeSpan.FromHours(1);

    private readonly IAppointmentRepository _appointments;
    private readonly TimeProvider _time;
    private readonly ILogger<AutoCompleteAppointmentsJob> _logger;

    public AutoCompleteAppointmentsJob(
        IAppointmentRepository appointments,
        TimeProvider time,
        ILogger<AutoCompleteAppointmentsJob> logger)
    {
        _appointments = appointments;
        _time = time;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        var now = _time.GetLocalNow().DateTime;
        var total = 0;

        while (true)
        {
            var batch = await _appointments.GetToAutoCompleteAsync(now - Grace, BatchSize);

            foreach (var appointment in batch)
            {
                appointment.Complete(now);
            }

            await _appointments.SaveAsync();
            total += batch.Count;

            if (batch.Count < BatchSize)
            {
                break;
            }
        }

        _logger.LogInformation("Auto-completed {Count} appointments", total);
    }
}