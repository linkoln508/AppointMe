using AppointMe.Application.Jobs;
using Hangfire;

namespace AppointMe.Infrastructure.Jobs;

public class HangfireBackgroundJobs : IBackgroundJobs
{
    private readonly IBackgroundJobClient _client;

    public HangfireBackgroundJobs(IBackgroundJobClient client)
    {
        _client = client;
    }

    public void EnqueueConfirmationEmail(Guid appointmentId)
    {
        // класс + метод + id
        _client.Enqueue<SendAppointmentEmailJob>(job => job.SendConfirmationAsync(appointmentId));
    }

    public void EnqueueCancellationEmail(Guid appointmentId)
    {
        _client.Enqueue<SendAppointmentEmailJob>(job => job.SendCancellationAsync(appointmentId));
    }

    public string ScheduleReminderEmail(Guid appointmentId, TimeSpan delay)
    {
        
        return _client.Schedule<SendAppointmentEmailJob>(job => job.SendReminderAsync(appointmentId), delay);
    }

    public void DeleteJob(string jobId)
    {
        _client.Delete(jobId);
    }
}