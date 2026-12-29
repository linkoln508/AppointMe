using System.Net;

namespace AppointMe.Application.Emails;

public class EmailContent
{
    public string Subject { get; set; } = string.Empty;

    public string HtmlBody { get; set; } = string.Empty;
}

public static class AppointmentEmails
{
    public static EmailContent Confirmation(AppointmentEmailInfo info)
    {
        return new EmailContent
        {
            Subject = $"Ви записані: {info.BusinessName}, {info.StartTime:dd.MM.yyyy HH:mm}",
            HtmlBody = $"""
                <p>Вітаємо, {Encode(info.CustomerName)}!</p>
                <p>Ваш запис підтверджено.</p>
                {Details(info)}
                <p>Якщо плани змінились, запис можна скасувати в особистому кабінеті.</p>
                """
        };
    }

    public static EmailContent Cancellation(AppointmentEmailInfo info)
    {
        return new EmailContent
        {
            Subject = $"Запис скасовано: {info.BusinessName}, {info.StartTime:dd.MM.yyyy HH:mm}",
            HtmlBody = $"""
                <p>Вітаємо, {Encode(info.CustomerName)}!</p>
                <p>Ваш запис скасовано.</p>
                {Details(info)}
                """
        };
    }

    public static EmailContent Reminder(AppointmentEmailInfo info)
    {
        return new EmailContent
        {
            Subject = $"Нагадування: {info.BusinessName}, {info.StartTime:dd.MM.yyyy HH:mm}",
            HtmlBody = $"""
                <p>Вітаємо, {Encode(info.CustomerName)}!</p>
                <p>Нагадуємо про ваш запис.</p>
                {Details(info)}
                <p>Якщо плани змінились, запис можна скасувати в особистому кабінеті.</p>
                """
        };
    }
    
    private static string Details(AppointmentEmailInfo info)
    {
        return $"""
            <ul>
                <li><b>Заклад:</b> {Encode(info.BusinessName)}</li>
                <li><b>Адреса:</b> {Encode(info.City)}, {Encode(info.Address)}</li>
                <li><b>Послуга:</b> {Encode(info.ServiceName)} ({info.Price:0.##} грн)</li>
                <li><b>Дата і час:</b> {info.StartTime:dd.MM.yyyy HH:mm}</li>
            </ul>
            """;
    }
    private static string Encode(string text) => WebUtility.HtmlEncode(text);
}