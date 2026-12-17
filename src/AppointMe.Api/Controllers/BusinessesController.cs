using AppointMe.Api.Data;
using AppointMe.Api.Exceptions;
using AppointMe.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppointMe.Api.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AppointMe.Api.Models.Schedule;
using AppointMe.Api.Models.Businesses;
using AppointMe.Api.Models.Common;

namespace AppointMe.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusinessesController : ControllerBase
    {
        private readonly IBusinessRepository _businesses;
        private readonly ICategoryRepository _categories;
        private readonly IAuthorizationService _authorization;
        private readonly IWorkingHoursRepository _workingHours;

        public BusinessesController(IBusinessRepository businesses, ICategoryRepository categories, IAuthorizationService authorization, IWorkingHoursRepository workingHours)
        {
            _businesses = businesses;
            _categories = categories;
            _authorization = authorization;
            _workingHours = workingHours;
        }


        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType<PagedResult<BusinessResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAll([FromQuery] PageRequest request, [FromQuery] BusinessFilter filter)
        {
            var businesses = await _businesses.GetAllAsync(filter, request.Page, request.PageSize);
            return Ok(businesses);
        }

        // для выпадающего списка городов
        [AllowAnonymous]
        [HttpGet("/api/cities")]
        [ProducesResponseType<List<string>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCities()
        {
            return Ok(await _businesses.GetCitiesAsync());
        }


        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        [ProducesResponseType<BusinessDetailsResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var business = await _businesses.GetByIdWithServicesAsync(id);
            return business == null ? NotFound() : Ok(business);
        }


        [Authorize(Roles = Roles.BusinessOwner)]
        [HttpPost]
        [ProducesResponseType<BusinessDetailsResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(CreateBusinessRequest request)
        {
            if (await _categories.GetByIdAsync(request.CategoryId) == null)
            {
                return Problem(detail: $"Category {request.CategoryId} does not exist.", statusCode: StatusCodes.Status400BadRequest);
            }

            // только разрешённые поля
            var business = new Business
            {
                CategoryId = request.CategoryId,
                Name = request.Name,
                Description = request.Description,
                City = request.City,
                Address = request.Address,
                Phone = request.Phone,
                OwnerId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!)
            };

            var newId = await _businesses.CreateAsync(business);

            var rows = DefaultWorkingHours.For(newId);
            await _workingHours.ReplaceWeekAsync(newId, rows);

            var created = await _businesses.GetByIdWithServicesAsync(newId);

            return CreatedAtAction(nameof(GetById), new { id = newId }, created);
        }


        [Authorize(Roles = Roles.BusinessOwnerOrAdmin)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateBusinessRequest request)
        {
            // бизнес ?
            var existingBusiness = await _businesses.GetByIdAsync(id);

            if (existingBusiness == null)
            {
                return NotFound();
            }

            // твой бизнес\ты админ)?
            var result = await _authorization.AuthorizeAsync(User, existingBusiness, "BusinessOwnerOfResource");

            if (!result.Succeeded)
            {
                throw new ForbiddenException("You don't have access to this business.");
            }

            // категория есть?
            if (await _categories.GetByIdAsync(request.CategoryId) == null)
            {
                return Problem(detail: $"Category {request.CategoryId} does not exist.", statusCode: StatusCodes.Status400BadRequest);
            }

            var business = new Business
            {
                Id = id,   // id из адреса
                CategoryId = request.CategoryId,
                Name = request.Name,
                Description = request.Description,
                City = request.City,
                Address = request.Address,
                Phone = request.Phone
            };

            var updated = await _businesses.UpdateAsync(business);
            return updated ? NoContent() : NotFound();
        }

        [Authorize(Roles = Roles.BusinessOwnerOrAdmin)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var business = await _businesses.GetByIdAsync(id);

            if(business == null)
            {
                return NotFound();
            }

            var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");

            if (!result.Succeeded)
            {
                throw new ForbiddenException("You don't have access to this business.");
            }

            var deleted = await _businesses.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}