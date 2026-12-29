namespace AppointMe.IntegrationTests;

public class FakeBackgroundJobs : IBackgroundJobs
{
    public List<Guid> ConfirmationEmails { get; } = new();

    public List<Guid> CancellationEmails { get; } = new();

    public List<Guid> ScheduledReminders { get; } = new();

    public List<string> DeletedJobs { get; } = new();

    public void EnqueueConfirmationEmail(Guid appointmentId) => ConfirmationEmails.Add(appointmentId);

    public void EnqueueCancellationEmail(Guid appointmentId) => CancellationEmails.Add(appointmentId);

    public string ScheduleReminderEmail(Guid appointmentId, TimeSpan delay)
    {
        ScheduledReminders.Add(appointmentId);
        return "fake-" + appointmentId;
    }

    public void DeleteJob(string jobId) => DeletedJobs.Add(jobId);
}