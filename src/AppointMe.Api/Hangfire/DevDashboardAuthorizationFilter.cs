using Hangfire.Dashboard;

namespace AppointMe.Api.Hangfire;
public class DevDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context) => true;
}