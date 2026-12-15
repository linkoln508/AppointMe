using AppointMe.Api.Auth;
using AppointMe.Api.Data;
using AppointMe.Api.Models.Appointments;
using AppointMe.Api.Models.Businesses;
using AppointMe.Api.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AppointMe.Api.Controllers
{
    [ApiController]
    [Route("api/me")]
    public class MeController : ControllerBase
    {
        private readonly IBusinessRepository _businesses;
        private readonly IAppointmentRepository _appointments;

        public MeController(IBusinessRepository businesses, IAppointmentRepository appointments)
        {
            _businesses = businesses;
            _appointments = appointments;
        }

        [Authorize(Roles = Roles.BusinessOwner)]
        [HttpGet("businesses")]
        [ProducesResponseType<List<BusinessResponse>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyBusinesses()
        {
            var userId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

            var businesses = await _businesses.GetByOwnerAsync(userId);

            return Ok(businesses);
        }
        [Authorize(Roles = Roles.Customer)]
        [HttpGet("appointments")]
        [ProducesResponseType<PagedResult<AppointmentResponse>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyAppointments([FromQuery] PageRequest request, [FromQuery] string scope = "upcoming")
        {
            if (scope != "upcoming" && scope != "past")
            {
                return Problem(detail: "scope must be upcoming or past", statusCode: StatusCodes.Status400BadRequest);
            }

            var userId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

            var list = await _appointments.GetForCustomerAsync(userId, scope == "upcoming", DateTime.Now, request.Page, request.PageSize);
            return Ok(list);
        }
    }
}