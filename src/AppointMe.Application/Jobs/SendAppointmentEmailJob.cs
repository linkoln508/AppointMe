using AppointMe.Application.Emails;
using Microsoft.Extensions.Logging;

namespace AppointMe.Application.Jobs;

public class SendAppointmentEmailJob
{
    private readonly IAppointmentRepository _appointments;
    private readonly IEmailSender _email;
    private readonly ILogger<SendAppointmentEmailJob> _logger;
    private readonly TimeProvider _time;
    public SendAppointmentEmailJob(
        IAppointmentRepository appointments,
        IEmailSender email,
        ILogger<SendAppointmentEmailJob> logger,
        TimeProvider time)
    {
        _appointments = appointments;
        _email = email;
        _logger = logger;
        _time = time;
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

    public async Task SendReminderAsync(Guid appointmentId)
    {
        var appointment = await _appointments.GetByIdAsync(appointmentId);
        var now = _time.GetLocalNow().DateTime;

        if (appointment == null || appointment.Status != AppointmentStatus.Confirmed)
        {
            _logger.LogInformation("Reminder skipped: appointment {AppointmentId} is not confirmed", appointmentId);
            return;
        }

        if (appointment.ReminderSentAt != null)
        {
            _logger.LogInformation("Reminder skipped: already sent for {AppointmentId}", appointmentId);
            return;
        }

        if (appointment.StartTime <= now)
        {
            return;
        }

        var info = await GetInfoAsync(appointmentId);
        if (info == null)
        {
            return;
        }

        var content = AppointmentEmails.Reminder(info);
        await _email.SendAsync(info.CustomerEmail, content.Subject, content.HtmlBody);

        appointment.ReminderSentAt = now;
        await _appointments.SaveAsync();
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