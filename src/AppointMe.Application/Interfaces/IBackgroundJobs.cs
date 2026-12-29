namespace AppointMe.Application.Interfaces;

public interface IBackgroundJobs
{
    void EnqueueConfirmationEmail(Guid appointmentId);

    void EnqueueCancellationEmail(Guid appointmentId);

    string ScheduleReminderEmail(Guid appointmentId, TimeSpan delay);

    void DeleteJob(string jobId);
}