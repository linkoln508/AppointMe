using AppointMe.Api.Auth;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppointMe.Application.Services;

namespace AppointMe.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;
        private readonly CatalogService _catalog;

        public CategoriesController(ICategoryRepository repository, IMapper mapper, CatalogService catalog)
        {
            _repository = repository;
            _mapper = mapper;
            _catalog = catalog;
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType<List<CategoryResponse>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _catalog.GetCategoriesAsync());
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        [ProducesResponseType<CategoryResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<CategoryResponse>(category));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost]
        [ProducesResponseType<CategoryResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            var category = new Category
            {
                Name = request.Name,
                Slug = request.Slug
            };

            // такой slug уже есть - 409
            var newId = await _repository.CreateAsync(category);

            return CreatedAtAction(nameof(GetById), new { id = newId }, _mapper.Map<CategoryResponse>(category));
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCategoryRequest request)
        {
            var category = new Category
            {
                Id = id,
                Name = request.Name,
                Slug = request.Slug
            };

            var updated = await _repository.UpdateAsync(category);

            return updated ? NoContent() : NotFound();
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            // категорию используют бизнесы - 409
            var deleted = await _repository.DeleteAsync(id);

            return deleted ? NoContent() : NotFound();
        }
    }
}