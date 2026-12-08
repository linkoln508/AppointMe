using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AppointMe.IntegrationTests;

public static class TestData
{
    private const string Password = "123321aA";

    // новый пользователь с ролью клиент, уже вошедший под ним
    public static async Task<HttpClient> CreateUserClientAsync(ApiFactory factory, string role)
    {
        var client = factory.CreateHttpsClient();
        var email = $"{Guid.NewGuid():N}@test.com";

        var register = await client.PostAsJsonAsync("/api/auth/register",
            new { email, password = Password, fullName = "Test " + role, accountType = role });
        register.EnsureSuccessStatusCode();

        var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        login.EnsureSuccessStatusCode();
        var auth = await login.Content.ReadFromJsonAsync<LoginResult>();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        return client;
    }

    // владелец, его бизнес(пн-пт 9-17) + услуга 30 минут = куда записываться
    public static async Task<BookingTarget> CreateBusinessWithServiceAsync(ApiFactory factory)
    {
        var owner = await CreateUserClientAsync(factory, "BusinessOwner");

        var businessResponse = await owner.PostAsJsonAsync("/api/businesses",
            new { name = "Test Barber", categoryId = 1, city = "Kharkiv", address = "Test 1" });
        businessResponse.EnsureSuccessStatusCode();
        var business = await businessResponse.Content.ReadFromJsonAsync<IdOnly>();

        var serviceResponse = await owner.PostAsJsonAsync($"/api/businesses/{business!.Id}/services",
            new { name = "Haircut", price = 400, durationMinutes = 30, isActive = true });
        serviceResponse.EnsureSuccessStatusCode();
        var service = await serviceResponse.Content.ReadFromJsonAsync<IdOnly>();

        return new BookingTarget
        {
            BusinessId = business.Id,
            ServiceId = service!.Id,
            StartTime = NextMondayAt10()
        };
    }

    // ближайший понедельник в 10
    private static string NextMondayAt10()
    {
        var day = DateTime.Today.AddDays(1);
        while (day.DayOfWeek != DayOfWeek.Monday)
        {
            day = day.AddDays(1);
        }
        return day.AddHours(10).ToString("yyyy-MM-ddTHH:mm:ss");
    }

    // ответа логина берём только токен
    private class LoginResult
    {
        public string AccessToken { get; set; } = string.Empty;
    }

    // из ответа берём только id
    private class IdOnly
    {
        public Guid Id { get; set; }
    }
}

// куда записываемся
public class BookingTarget
{
    public Guid BusinessId { get; set; }
    public Guid ServiceId { get; set; }
    public string StartTime { get; set; } = string.Empty;
}