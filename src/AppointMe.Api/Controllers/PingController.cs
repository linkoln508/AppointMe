using Microsoft.AspNetCore.Authorization;
using AppointMe.Api.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AppointMe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PingController : ControllerBase
{
    private readonly AppOptions _app;
    private readonly IWebHostEnvironment _environment;

    public PingController(IOptions<AppOptions> app, IWebHostEnvironment environment)
    {
        _app = app.Value;
        _environment = environment;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Ping()
    {
        var response = new
        {
            status = "ok",
            environment = _environment.EnvironmentName,
            serverTime = DateTime.Now,
            appName = _app.Name
        };

        return Ok(response);
    }
}
