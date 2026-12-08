using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AppointMe.IntegrationTests;

[Collection("api")]
public class BookingTests
{
    private readonly ApiFactory _factory;

    // Передаёт сюда запущенный ApiFactory(тестовый стенд)
    public BookingTests(ApiFactory factory)
    {
        _factory = factory;
    }

    // Первая запись - 201, повтор - 409
    [Fact]
    public async Task Book_SameSlotTwice_SecondGets409()
    {
        // Подготовка: место для записи и один клиент
        var target = await TestData.CreateBusinessWithServiceAsync(_factory);
        var customer = await TestData.CreateUserClientAsync(_factory, "Customer");
        var body = new { businessId = target.BusinessId, serviceId = target.ServiceId, startTime = target.StartTime };

        // Действие: два запроса ПО ОЧЕРЕДИ
        var first = await customer.PostAsJsonAsync("/api/appointments", body);
        var second = await customer.PostAsJsonAsync("/api/appointments", body);

        // Проверка
        first.StatusCode.Should().Be(HttpStatusCode.Created);
        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    // 20 клиентов на одно время
    [Fact(Skip = "W03-T08: double booking is not fixed yet")]
    public async Task Book_SameSlotInParallel_OnlyOneSucceeds()
    {
        // Место для записи и 20 клиентов
        var target = await TestData.CreateBusinessWithServiceAsync(_factory);
        var customers = new List<HttpClient>();
        for (int i = 0; i < 50; i++)
        {
            customers.Add(await TestData.CreateUserClientAsync(_factory, "Customer"));
        }
        var body = new { businessId = target.BusinessId, serviceId = target.ServiceId, startTime = target.StartTime };

        var requests = customers.Select(c => c.PostAsJsonAsync("/api/appointments", body));
        var responses = await Task.WhenAll(requests);

        // Проверка
        responses.Count(r => r.StatusCode == HttpStatusCode.Created).Should().Be(1);
        responses.Count(r => r.StatusCode == HttpStatusCode.Conflict).Should().Be(49);

        // Проверка базы
        await using var db = _factory.CreateDbContext();
        var count = await db.Appointments.CountAsync(a => a.BusinessId == target.BusinessId);
        count.Should().Be(1);
    }
}