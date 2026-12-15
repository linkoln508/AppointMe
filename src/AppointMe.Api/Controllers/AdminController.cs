using AppointMe.Api.Auth;
using AppointMe.Api.Models;
using AppointMe.Api.Models.Admin;
using AppointMe.Api.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AppointMe.Api.Data;

namespace AppointMe.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public class AdminController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBusinessRepository _businesses;

    public AdminController(UserManager<ApplicationUser> userManager, IBusinessRepository businesses)
    {
        _userManager = userManager;
        _businesses = businesses;
    }

    [HttpGet("users")]
    [ProducesResponseType<PagedResult<AdminUserResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsers([FromQuery] PageRequest request)
    {
        // страница пользователей
        var users = await _userManager.Users
            .OrderBy(u => u.Email)
            .ThenBy(u => u.Id)
            .ToPagedResultAsync(request.Page, request.PageSize);

        var result = new List<AdminUserResponse>();

        // роли только для пользователей
        foreach (var user in users.Items)
        {
            var roles = await _userManager.GetRolesAsync(user);

            result.Add(new AdminUserResponse
            {
                Id = user.Id,
                Email = user.Email!,
                FullName = user.FullName,
                Roles = roles.ToList(),
                IsBlocked = user.IsBlocked
            });
        }

        return Ok(new PagedResult<AdminUserResponse>
        {
            Items = result,
            Page = users.Page,
            PageSize = users.PageSize,
            TotalCount = users.TotalCount
        });
    }

    [HttpPost("users/{id:guid}/block")]
    public async Task<IActionResult> BlockUser(Guid id)
    {
        var currentUserId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        if (id == currentUserId)
        {
            return Problem(detail: "Admin cannot block themself.", statusCode: StatusCodes.Status400BadRequest);
        }

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound();
        }

        user.IsBlocked = true;
        await _userManager.UpdateAsync(user);

        return NoContent();
    }

    [HttpPost("users/{id:guid}/unblock")]
    public async Task<IActionResult> UnblockUser(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound();
        }

        user.IsBlocked = false;
        await _userManager.UpdateAsync(user);

        return NoContent();
    }

    [HttpGet("businesses")]
    [ProducesResponseType<PagedResult<AdminBusinessResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBusinesses([FromQuery] PageRequest request)
    {
        return Ok(await _businesses.GetAllForAdminAsync(request.Page, request.PageSize));
    }

    [HttpPost("businesses/{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateBusiness(Guid id)
    {
        return await _businesses.SetActiveAsync(id, false) ? NoContent() : NotFound();
    }

    [HttpPost("businesses/{id:guid}/activate")]
    public async Task<IActionResult> ActivateBusiness(Guid id)
    {
        return await _businesses.SetActiveAsync(id, true) ? NoContent() : NotFound();
    }
}