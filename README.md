# AppointMe

AppointMe is a small booking app. Customers can find local businesses (barbers, hair salons, massage and so on), look at their services and book a time. The backend is an ASP.NET Core Web API, the frontend is a simple site on jQuery.

## Database

We use PostgreSQL 17 running in Docker. Tables are created by EF Core migrations (they are in `src/AppointMe.Infrastructure/Migrations`).

First time setup:

1. Install Docker Desktop.
2. Clone the repo.
3. Copy `.env.example` to `.env` and put your own password there.
4. Start the database from the repo root: `docker compose up -d`
5. Install the EF Core tool (only once): `dotnet tool install --global dotnet-ef`
6. Create the tables (from the repo root):
   `dotnet ef database update --project src/AppointMe.Infrastructure --startup-project src/AppointMe.Api`

To look at the data in DBeaver or pgAdmin use host `localhost`, port `5432`, and the database name, user and password from your `.env`.

Stop the database: `docker compose down`

If you change a model or a configuration, add a new migration (from the repo root):
`dotnet ef migrations add MigrationName --project src/AppointMe.Infrastructure --startup-project src/AppointMe.Api`

`--project` is where the DbContext and migrations are, `--startup-project` is where the settings and the connection string come from.

The old SQL scripts are still in `docs/legacy`, just for history.

## Running the API

1. You need the .NET 10 SDK.
2. Put the connection string into User Secrets (run it from `src/AppointMe.Api`, use the password from `.env`):
   `dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=appointme;Username=appointme;Password=YOUR_PASSWORD"`
3. Run `dotnet run` in `src/AppointMe.Api`.
4. Swagger is at `https://localhost:7057/swagger`.
5. On a fresh clone run `dotnet restore` first, and trust the dev certificate once: `dotnet dev-certs https --trust`. From the command line start the API with `dotnet run --launch-profile https`, otherwise only http on port 5221 starts and the site can't reach the API.

## Passwords

A password needs at least 8 characters and at least one digit. Capital letters and special characters are not required. One email can be registered only once.

These rules are set in `Program.cs` (in `AddIdentityCore`).

## Login and tokens

- `POST /api/auth/register` creates an account. The account type is `Customer` or `BusinessOwner`.
- `POST /api/auth/login` gives you a JWT token. It works for 60 minutes.
- `GET /api/auth/me` shows who you are (send the token in the `Authorization: Bearer <token>` header).

If the email or the password is wrong, you get `401` and always the same message, so nobody can find out which emails are registered. If the user is blocked, you get `403`: the password is right, but the user is not allowed in.

The secret key for signing tokens is in User Secrets:
`dotnet user-secrets set "Jwt:Key" "<at least 32 characters>" --project src/AppointMe.Api`

## Roles and the admin

There are three roles: `Customer`, `BusinessOwner` and `Admin`. Their names are in `Auth/Roles.cs`, and the roles are added to the database by the `SeedRoles` migration. You can register only as `Customer` or `BusinessOwner`, nobody can register as `Admin`.

The admin account is created by `AdminSeeder` when the app starts (only if it doesn't exist yet). The email comes from `Seed:AdminEmail` in `appsettings.json`, and the password from User Secrets, so it never gets into git (at least 8 characters and one digit):

```
dotnet user-secrets set "Seed:AdminPassword" "<your password>" --project src/AppointMe.Api
```

The role is saved inside the token. So if you change someone's role, they will see it only after they log in again.

## Admin page

The admin can see all users and all businesses (inactive too), block and unblock users and turn businesses off and on. API: `/api/admin/*`, only for `Admin`. On the site it's the admin page.

An admin can't block themself (`400`). A blocked user can't log in (`403`).

Known problem: if a user is blocked while logged in, their token still works until it expires (up to 60 minutes). Ways to fix it: shorter tokens, checking `IsBlocked` on every request (middleware or a policy), or refresh tokens. Not done yet.

### Who can do what

| Endpoint | Who can call it |
|---|---|
| `POST /api/auth/register`, `POST /api/auth/login` | Anyone |
| `GET /api/auth/me` | Any logged in user |
| `GET /api/ping` | Anyone |
| `GET /api/categories`, `GET /api/categories/{id}` | Anyone |
| `POST/PUT/DELETE /api/categories` | Only `Admin` |
| `GET /api/businesses`, `GET /api/businesses/{id}` | Anyone |
| `GET /api/businesses/{id}/services`, `GET .../services/{serviceId}` | Anyone |
| `POST /api/businesses` | `BusinessOwner` (the owner is taken from the token) |
| `PUT/DELETE /api/businesses/{id}` | The owner of this business or `Admin` |
| `POST/PUT/DELETE /api/businesses/{id}/services` | The owner of this business or `Admin` |
| `GET /api/me/businesses` | `BusinessOwner` (only their own businesses) |
| `GET/POST /api/admin/...` | Only `Admin` |

Without a token the API returns `401`. With a token but the wrong role it returns `403`.
By default every endpoint needs a login (this is the fallback policy). Public ones have `[AllowAnonymous]`.
When an owner creates a business, `ownerId` is taken from the token, not from the request body, so you can't create a business for someone else.

### Checking the role vs checking the owner

Checking the role (`[Authorize(Roles = ...)]`) only answers "what kind of user is this?". It looks at the role in the token and doesn't know anything about the business in the request.

Checking the owner answers "is this business yours?". For that we need the business itself, so the controller first loads it from the database and then calls `IAuthorizationService.AuthorizeAsync(User, business, "BusinessOwnerOfResource")`. `BusinessOwnerHandler` compares the `OwnerId` of the business with the user id from the token. Admin is allowed for any business.

We need both: the role check lets only owners and admins into the method, and the owner check decides if this exact business can be changed. If the business doesn't exist you get `404`, if it's not yours you get `403`.

## Frontend

The site is just HTML, CSS and jQuery, there is no build step. It's in `src/web` and it talks to the API with Ajax requests from the browser.

Install the small web server once:

```
dotnet tool install --global dotnet-serve
```

To run it:

1. Start Docker Desktop (the database must be running).
2. Start the API.
3. From the repo root run:

```
dotnet serve --directory src/web --port 5500
```

4. Open `http://localhost:5500`.

The API address is in `src/web/js/config.js` (`API_URL`). If your API runs on another port, change it there.

Tip: keep "Disable cache" on in DevTools (F12, Network tab). Otherwise the browser can keep old JS files and your changes won't show up.

### CORS

The site (port 5500) and the API (port 7057) are different origins for the browser, and by default the browser doesn't let one origin read answers from another. So the API allows `http://localhost:5500` with the `Frontend` CORS policy in `Program.cs`. That's why the site has to run on port 5500.

### Login on the frontend

After login we save the token, the time when it expires and the user info in `localStorage`. The logic for this is in `js/auth.js`:

- it adds the token to every request to the API;
- if the API answers `401`, it logs the user out and sends them to the login page;
- it builds the menu in the header for the user's role;
- `requireRole` closes pages for the wrong roles (a guest goes to the login page and comes back after login, a user with the wrong role gets the Forbidden page).

These page checks are just for convenience. The real protection is in the API.

**The risk of `localStorage`:** any JavaScript on our pages can read it. If someone manages to put their own script on our site (this is called XSS), the script can steal the token and use the API as that user until the token expires. To make this harder, we never put data from the API into the page as raw HTML, only as text (`escapeHtml` in `js/utils.js` and `.text()`). Tokens also live only 60 minutes. A safer option would be an `httpOnly` cookie (JavaScript can't read it), but then we'd need CSRF protection and a different setup on the API side, so for this project we keep `localStorage`.


## Working hours

Each business has a weekly schedule in the `working_hours` table, one row per day.
Days are stored like .NET `DayOfWeek`: 0 = Sunday, 1 = Monday ... 6 = Saturday.

- `GET /api/businesses/{id}/working-hours` - anyone can see it. Always returns 7 days,
  if a day is missing in the db it comes back as closed.
- `PUT /api/businesses/{id}/working-hours` - only the owner (or admin). Sends the whole
  week (7 days) and it replaces the old one.

Rules checked on PUT: `WorkingWeekValidator` checks the week (exactly 7 days, no day twice)
and runs `WorkingDayDtoValidator` for every day (closed day has no times, open < close,
break is optional but if it's there it needs both ends and must be inside open hours).

Default hours: when a new business is created (`BusinessesController.Create`) it gets
Mon-Fri 09:00-17:00, Sat and Sun closed. The days are built in `DefaultWorkingHours.For()`.

## Validation

All request DTOs are checked with FluentValidation. Every DTO has its own validator class next to it (for example `CreateBusinessRequestValidator`), and the DTOs themselves have no `[Required]` / `[MaxLength]` attributes anymore.

The validators run in `ValidationFilter` (an action filter), before the controller method. If something is wrong, the API returns `400` with all errors at once, in the `ValidationProblemDetails` format:

```json
{
  "title": "Дані заповнені з помилками.",
  "status": 400,
  "errors": {
    "Name": ["'Name' не може бути порожнім."],
    "Phone": ["Телефон може містити лише цифри, пробіли та +."]
  }
}
```

I didn't use the automatic validation from `FluentValidation.AspNetCore`, because it's deprecated: it's sync only (async rules throw), works only with MVC and is hard to debug. A small own filter does the same job and is easy to read.

### Input validation vs business rules

These are two different things:

- **Input validation** (FluentValidation) - is the data OK by itself? Name not empty, price > 0, duration is a multiple of 5, open time before close time. We don't need the database for this. Wrong input -> `400`.
- **Business rules** (controllers / domain) - the data is OK, but it's not allowed right now. The slot is already taken, the category doesn't exist, the appointment is in the past and can't be cancelled. We need the database (or the current state) for this. -> `409` or `404`.

So "10:00 is taken" is not a validation error, it's a conflict with what is already in the database.

Note: FluentValidation shows its default messages in the language of the system, our own messages are set with `WithMessage`.

## Errors

All errors from the API come in one format - `ProblemDetails` (RFC 9457):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "Slot is not available.",
  "traceId": "00-..."
}
```

Controllers don't use `try/catch` anymore. When something is wrong they just throw our own exception, and `GlobalExceptionHandler` (`IExceptionHandler`) turns it into the right status code:

| Exception | Status |
|---|---|
| `NotFoundException` | 404 |
| `ForbiddenException` | 403 |
| `ConflictException` | 409 |
| `DbUpdateConcurrencyException` (day was changed, `xmin`) | 409 |
| Postgres `23505` unique violation (duplicate) | 409 |
| Postgres `23503` foreign key violation (record is used) | 409 |
| anything else | 500 |

For `500` the real message is shown only in Development, outside of it the client gets a generic text. Expected errors (404/403/409) go to the log as `Warning`, `500` goes as `Error` with the full stack trace.

`traceId` is the id of the request, with it you can find the error in the logs. Validation errors (`400`) have it too.

Simple input checks (like "date is required" in slots) still return `400` from the controller, but with `Problem(...)`, so the format is the same.

## Pagination

Lists that can grow are returned page by page:

- `GET /api/businesses?page=1&pageSize=20` (filters and sort are described below)
- `GET /api/admin/users`, `GET /api/admin/businesses`
- `GET /api/me/appointments`

The response looks like this:

```json
{
  "items": [ ... ],
  "page": 1,
  "pageSize": 20,
  "totalCount": 37,
  "totalPages": 2
}
```

Defaults are `page=1`, `pageSize=20`. `page` must be at least 1 and `pageSize` from 1 to 100, otherwise `400` (`PageRequestValidator`).

The paging is done in the database, not in memory. `ToPagedResultAsync` (an extension method for `IQueryable`) runs two SQL queries: `COUNT(*)` for the total and `LIMIT / OFFSET` for one page. You can see it in the API console, EF logs the SQL in Development.

### Why the order must be stable

Every list is sorted by something plus `Id` (for example `ORDER BY name, id`). If two rows have the same name, the database doesn't promise in which order it returns them, and the order can change between two requests. Then the same business can show up on page 1 and page 2, and another one is never shown. `Id` is unique, so with it the order is always the same.

### Offset vs keyset

Offset is simple, but it gets slow on big tables: for `OFFSET 100000` the database still has to go through 100000 rows and throw them away. Also if someone adds a row while you are paging, the items move and you can see one twice.

Keyset (cursor) pagination says "give me the next 20 after this last item" (`WHERE (name, id) > (@lastName, @lastId) LIMIT 20`). It uses the index and is fast on any page, but you can't jump to page 50 directly, only go next/prev. For our small lists offset is fine.

## Settings (Options pattern)

Settings are not read with strings like `configuration["Jwt:Key"]` anymore. Every section of `appsettings.json` has its own class:

| Class | Section | What's inside |
|---|---|---|
| `JwtOptions` | `Jwt` | Issuer, Audience, Key (in User Secrets), LifetimeMinutes |
| `SeedOptions` | `Seed` | admin email and password (optional) |
| `BookingOptions` | `Booking` | `MaxDaysAhead` = 60 |
| `RequestTimingOptions` | `RequestTiming` | `SlowThresholdMs` |
| `AppOptions` | `App` | app name |

They are registered in `Program.cs` like this:

```csharp
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

The checks are normal attributes (`[Required]`, `[MinLength]`, `[Range]`). Because of `ValidateOnStart` a broken config is found when the app starts, not later on some request. For example, without a JWT key (or with a short one) the app doesn't start:

```
OptionsValidationException: DataAnnotation validation failed for 'JwtOptions' members: 'Key' with the error: 'Jwt:Key must be at least 32 characters.'
```

Classes get the settings through DI, for example `IOptions<BookingOptions>` in `SlotsController`.

`IOptions` vs `IOptionsSnapshot` vs `IOptionsMonitor`:

- `IOptions<T>` - read once, the value never changes while the app runs. We use this one.
- `IOptionsSnapshot<T>` - read again for every request (scoped), so a changed `appsettings.json` is picked up on the next request.
- `IOptionsMonitor<T>` - always the current value plus an `OnChange` event. It's a singleton, so it's for long-living services (background jobs, middleware).

## Filtering and sorting

```
GET /api/businesses?city=Харків&categoryId=1&sort=name&page=1&pageSize=20
```

- `city` - optional, case-insensitive (`харків` finds `Харків`)
- `categoryId` - optional
- `sort` - `name` (A-Z, default), `-name` (Z-A), `newest`

All filters are optional and work together. In the repository every filter is just one more `Where`, added only if it was passed:

```csharp
var query = _db.Businesses.Where(b => b.IsActive);

if (filter.CategoryId != null)
    query = query.Where(b => b.CategoryId == filter.CategoryId);

if (!string.IsNullOrWhiteSpace(filter.City))
    query = query.Where(b => b.City.ToLower() == city);
```

Nothing goes to the database until `ToPagedResultAsync`, so in the end it's one SQL query with all the `WHERE`s, and the total count also counts only filtered rows. No need for a separate query for every combination of filters.

Sort is a whitelist. `BusinessFilterValidator` allows only `name`, `-name` and `newest`, anything else is `400`. In the repository a `switch` picks one of three ready `OrderBy`s, so the text from the user never becomes part of the query.

`GET /api/cities` returns the cities of active businesses without duplicates, for the dropdown on the main page.

## Logging (Serilog + Seq)

Logs are written with Serilog to three places (sinks), all set in the `Serilog` section of `appsettings.json`:

- Console - short lines for reading while developing
- File - `logs/appointer-<date>.log`, a new file every day, the last 7 are kept (`logs/` is in .gitignore)
- Seq - a log viewer with search, runs in Docker

Start Seq together with the database:

```
docker compose up -d
```

Then open `http://localhost:5341`.

Every request gets one line from `UseSerilogRequestLogging`, for example `HTTP POST /api/appointments responded 201 in 45 ms`. Request bodies and headers are not logged, so passwords and tokens don't end up in the logs.

Every log line also has `UserId` (or `anonymous`), `TraceId`, `Application` and `Environment`. `UserId` and `TraceId` are added by `LogContextMiddleware`. `TraceId` is the id of one request, the same one the client gets in an error response, so you can find all lines of that request.

Logs use message templates, not string interpolation:

```csharp
_logger.LogInformation($"Booked {id}");                 // just text
_logger.LogInformation("Booked {AppointmentId}", id);   // text + a separate AppointmentId field
```

With the second one you can search in Seq like `AppointmentId = '...'` or `UserId = '...' and StatusCode >= 400`.

Business events that are logged: appointment booked, cancelled, completed, and concurrency conflicts (two people booking the same slot).

EF Core SQL is logged on Information level only in Development (`appsettings.Development.json`), in other environments it's Warning.

## Indexes

Migration `AddSearchIndexes` adds indexes for the most used queries: `appointments(business_id, start_time)` for slots, `appointments(customer_id, start_time)` for "My appointments" and `businesses(lower(city))` for the city filter. The `EXPLAIN ANALYZE` plans before and after, and why the indexes look like this, are in [docs/indexes.md](docs/indexes.md).

## Project structure (Clean Architecture)

The code is split into four projects. Arrows show who knows about whom:

```
Api  ->  Application  ->  Domain
 |                         ^
 +---> Infrastructure -----+
```

- `AppointMe.Domain` - entities and rules: `Appointment.Cancel/Complete`, `SlotCalculator`, `Roles`. No packages.
- `AppointMe.Application` - DTOs, validators, AutoMapper profiles, repository interfaces, `ICurrentUser`, and services with the business logic: `BookingService` (book, cancel, complete, business day list) and `SlotService` (free slots).
- `AppointMe.Infrastructure` - EF Core `DbContext`, configurations, migrations, repositories, Identity user.
- `AppointMe.Api` - controllers, JWT, middleware, `CurrentUser` (reads the user from the token).

Each layer registers its own stuff in `DependencyInjection.cs`: `AddApplication()` and `AddInfrastructure(config)`. Controllers only take the request, call a service or repository and return the result.

The services use `TimeProvider` instead of `DateTime.Now`, so tests can set any time.

Why it's done like this and what it costs: `docs/adr/003-clean-architecture.md`.
