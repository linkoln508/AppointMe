using AppointMe.Api.Data;
using AppointMe.Api.Models;
using AppointMe.Api.Models.Schedule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppointMe.Api.Auth;

namespace AppointMe.Api.Controllers;

[ApiController]
[Route("api/businesses/{businessId:guid}/working-hours")]
public class WorkingHoursController : ControllerBase
{
    private readonly IWorkingHoursRepository _workingHours;
    private readonly IBusinessRepository _businesses;
    private readonly IAuthorizationService _authorization;

    public WorkingHoursController(IWorkingHoursRepository workingHours, IBusinessRepository businesses, IAuthorizationService authorization)
    {
        _workingHours = workingHours;
        _businesses = businesses;
        _authorization = authorization;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Get(Guid businessId)
    {
        if(await _businesses.GetByIdAsync(businessId) == null)
            {
                return NotFound();
            }

        var rows = await _workingHours.GetByBusinessIdAsync(businessId);

        var week = new List<WorkingDayDto>();

        for (int i = 0; i < 7; i++)
        {
            var day = (DayOfWeek)i;

            var row = rows.FirstOrDefault(r => r.DayOfWeek == day);

            if (row == null)
            {
                week.Add(new WorkingDayDto { DayOfWeek = day, IsClosed = true });
            }
            else
            {
                week.Add(new WorkingDayDto{ 
                            DayOfWeek = row.DayOfWeek,
                            IsClosed = row.IsClosed,
                            OpenTime = row.OpenTime,
                            CloseTime = row.CloseTime,
                            BreakStart = row.BreakStart,
                            BreakEnd = row.BreakEnd
            });
            }

        }
        return Ok(week);
    }

    [Authorize(Roles = Roles.BusinessOwnerOrAdmin)]
    [HttpPut]
    public async Task<IActionResult> Put(Guid businessId, List<WorkingDayDto> days)
    {
        var business = await _businesses.GetByIdAsync(businessId);
        if(business == null)
            {
                return NotFound();
            }
        
        var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");

            if (!result.Succeeded)
            {
                return Forbid();
            }

        var error = WorkingWeekValidator.Validate(days);
        if(error != null)
        {
            return BadRequest(error);
        }

        var rows = days.Select(d => new WorkingHours
        {
            BusinessId = businessId,
            DayOfWeek = d.DayOfWeek,
            IsClosed = d.IsClosed,
            OpenTime = d.OpenTime,
            CloseTime = d.CloseTime,
            BreakStart = d.BreakStart,
            BreakEnd = d.BreakEnd
        }).ToList();

        await _workingHours.ReplaceWeekAsync(businessId, rows);
        
        return NoContent();
    }
}
