using AppointMe.Application.Interfaces;

namespace AppointMe.IntegrationTests;

public class FakeBackgroundJobs : IBackgroundJobs
{
    public List<Guid> ConfirmationEmails { get; } = new();

    public List<Guid> CancellationEmails { get; } = new();

    public void EnqueueConfirmationEmail(Guid appointmentId) => ConfirmationEmails.Add(appointmentId);

    public void EnqueueCancellationEmail(Guid appointmentId) => CancellationEmails.Add(appointmentId);
}