using AppointMe.Api.Auth;
using AppointMe.Api.Data;
using AppointMe.Api.Models;
using AppointMe.Api.Models.Services;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointMe.Api.Controllers
{
    [ApiController]
    [Route("api/businesses/{businessId:guid}/services")]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceRepository _services;
        private readonly IBusinessRepository _businesses;
        private readonly IAuthorizationService _authorization;
        private readonly IMapper _mapper;   // для Map в конверт

        public ServicesController(IServiceRepository services, IBusinessRepository businesses, IAuthorizationService authorization, IMapper mapper)
        {
            _services = services;
            _businesses = businesses;
            _authorization = authorization;
            _mapper = mapper;
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType<List<ServiceResponse>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(Guid businessId)
        {
            if (await _businesses.GetByIdAsync(businessId) == null)
            {
                return NotFound();
            }

            var services = await _services.GetAllByBusinessAsync(businessId);

            return Ok(services);
        }

        [AllowAnonymous]
        [HttpGet("{serviceId:guid}")]
        [ProducesResponseType<ServiceResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(Guid businessId, Guid serviceId)
        {
            var service = await _services.GetByIdAsync(businessId, serviceId);

            if (service == null)
            {
                return NotFound();
            }

            // сущность = конверт в памяти
            return Ok(_mapper.Map<ServiceResponse>(service));
        }

        [Authorize(Roles = Roles.BusinessOwnerOrAdmin)]
        [HttpPost]
        [ProducesResponseType<ServiceResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(Guid businessId, CreateServiceRequest request)
        {
            var business = await _businesses.GetByIdAsync(businessId);

            if (business == null)
            {
                return NotFound();
            }

            var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");

            if (!result.Succeeded)
            {
                return Forbid();
            }

            if (request.DurationMinutes % 5 != 0)
            {
                return BadRequest("Duration must be a multiple of 5 minutes.");
            }

            var service = new Service
            {
                BusinessId = businessId,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                DurationMinutes = request.DurationMinutes
            };

            var newId = await _services.CreateAsync(service);
            var created = await _services.GetByIdAsync(businessId, newId);

            return CreatedAtAction(nameof(GetById), new { businessId, serviceId = newId }, _mapper.Map<ServiceResponse>(created));
        }

        [Authorize(Roles = Roles.BusinessOwnerOrAdmin)]
        [HttpPut("{serviceId:guid}")]
        public async Task<IActionResult> Update(Guid businessId, Guid serviceId, UpdateServiceRequest request)
        {
            var business = await _businesses.GetByIdAsync(businessId);

            if (business == null)
            {
                return NotFound();
            }

            var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");

            if (!result.Succeeded)
            {
                return Forbid();
            }

            if (request.DurationMinutes % 5 != 0)
            {
                return BadRequest("Duration must be a multiple of 5 minutes.");
            }

            var service = new Service
            {
                Id = serviceId,
                BusinessId = businessId,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                DurationMinutes = request.DurationMinutes,
                IsActive = request.IsActive
            };

            var updated = await _services.UpdateAsync(service);
            return updated ? NoContent() : NotFound();
        }

        [Authorize(Roles = Roles.BusinessOwnerOrAdmin)]
        [HttpDelete("{serviceId:guid}")]
        public async Task<IActionResult> Delete(Guid businessId, Guid serviceId)
        {
            var business = await _businesses.GetByIdAsync(businessId);

            if (business == null)
            {
                return NotFound();
            }

            var result = await _authorization.AuthorizeAsync(User, business, "BusinessOwnerOfResource");

            if (!result.Succeeded)
            {
                return Forbid();
            }

            var deleted = await _services.DeleteAsync(businessId, serviceId);
            return deleted ? NoContent() : NotFound();
        }
    }
}