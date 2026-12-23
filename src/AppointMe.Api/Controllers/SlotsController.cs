using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointMe.Api.Controllers;

[ApiController]
[Route("api/businesses/{businessId:guid}/services/{serviceId:guid}/slots")]
public class SlotsController : ControllerBase
{
    private readonly SlotService _slots;

    public SlotsController(SlotService slots)
    {
        _slots = slots;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Get(Guid businessId, Guid serviceId, [FromQuery] DateOnly? date)
    {
        if (date == null)
        {
            return Problem(detail: "date is required, e.g. ?date=2026-12-04", statusCode: StatusCodes.Status400BadRequest);
        }

        var response = await _slots.GetSlotsAsync(businessId, serviceId, date.Value);
        return Ok(response);
    }
}
