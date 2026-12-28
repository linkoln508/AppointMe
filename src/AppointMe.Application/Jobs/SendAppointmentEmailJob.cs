using AppointMe.Application.Emails;
using Microsoft.Extensions.Logging;

namespace AppointMe.Application.Jobs;

public class SendAppointmentEmailJob
{
    private readonly IAppointmentRepository _appointments;
    private readonly IEmailSender _email;
    private readonly ILogger<SendAppointmentEmailJob> _logger;

    public SendAppointmentEmailJob(
        IAppointmentRepository appointments,
        IEmailSender email,
        ILogger<SendAppointmentEmailJob> logger)
    {
        _appointments = appointments;
        _email = email;
        _logger = logger;
    }

    public async Task SendConfirmationAsync(Guid appointmentId)
    {
        var info = await GetInfoAsync(appointmentId);
        if (info == null)
        {
            return;
        }

        var content = AppointmentEmails.Confirmation(info);
        // ошибку не ловить, увидит падение и повторит задачу
        await _email.SendAsync(info.CustomerEmail, content.Subject, content.HtmlBody);
    }

    public async Task SendCancellationAsync(Guid appointmentId)
    {
        var info = await GetInfoAsync(appointmentId);
        if (info == null)
        {
            return;
        }

        var content = AppointmentEmails.Cancellation(info);
        await _email.SendAsync(info.CustomerEmail, content.Subject, content.HtmlBody);
    }

    private async Task<AppointmentEmailInfo?> GetInfoAsync(Guid appointmentId)
    {
        var info = await _appointments.GetEmailInfoAsync(appointmentId);

        if (info == null || string.IsNullOrWhiteSpace(info.CustomerEmail))
        {
            _logger.LogWarning("Email skipped: no data for appointment {AppointmentId}", appointmentId);
            return null;
        }

        return info;
    }
}