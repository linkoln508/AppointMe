namespace AppointMe.Application.Interfaces;

public interface IBackgroundJobs
{
    void EnqueueConfirmationEmail(Guid appointmentId);

    void EnqueueCancellationEmail(Guid appointmentId);
}