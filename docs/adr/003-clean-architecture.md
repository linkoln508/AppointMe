# ADR 003: Clean Architecture

## Why now

All the logic lived in one project, `AppointMe.Api`. `AppointmentsController` did everything: loaded data, checked the slot, changed statuses, built the response. To test booking you needed HTTP and a real database. In week 5 we add background jobs and in week 7 message consumers, and they need the same booking logic. Without a split I would have to copy it.

## What we did

The project is split into four projects:

- `AppointMe.Domain` - entities and rules (`Appointment.Cancel`, `SlotCalculator`, `Roles`). Knows nothing.
- `AppointMe.Application` - DTOs, validators, repository interfaces, `ICurrentUser`, services with the business logic (`BookingService`, `SlotService`). Knows only Domain.
- `AppointMe.Infrastructure` - EF Core `DbContext`, configurations, migrations, repositories, Identity. Knows Application and Domain.
- `AppointMe.Api` - controllers, JWT, middleware, `CurrentUser`. Knows Application and Infrastructure (Infrastructure only for DI registration).

Each layer has its own `DependencyInjection.cs` (`AddApplication()`, `AddInfrastructure(config)`), so `Program.cs` just calls them.

Booking logic moved from the controllers to `BookingService` and `SlotService`. Controllers now only take the HTTP request, call the service and return the result. The service gets the current user through `ICurrentUser` (not `HttpContext`) and the time through `TimeProvider` (not `DateTime.Now`), so it can be tested without HTTP and with any "now".

## Repositories or IAppDbContext

We kept repositories. With `IAppDbContext` Application would need EF Core (`DbSet`), and we wanted Application to not depend on it. Repositories were already there and covered by tests. I asked Artur, he said it's fine to keep them.

## What we didn't move

The other controllers (Businesses, Services, Categories, WorkingHours, Me, Admin, Auth) are simple CRUD: they call a repository or `UserManager` and return the result. There is no real business logic there, so we didn't make services for them. We'll move them if they get logic.

## What it costs

- More projects and files, more jumping between them.
- More indirection: controller -> service -> repository interface -> EF repository.
- `dotnet ef` commands now need `--project` and `--startup-project`.

## What we get

- Booking logic can be tested without HTTP and a database.
- The same logic can be used from a background job or a message consumer later.
- The dependency rule is checked by the compiler: Domain can't use EF or HTTP even by accident.
