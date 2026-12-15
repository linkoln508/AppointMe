using AppointMe.Api.Auth;
using AppointMe.Api.Data;
using AppointMe.Api.Models;
using AppointMe.Api.Models.Categories;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointMe.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;

        public CategoriesController(ICategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType<List<CategoryResponse>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _repository.GetAllAsync();
            return Ok(categories);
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

            // такой slug уже есть -> 409 в GlobalExceptionHandler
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
            // категорию используют бизнесы -> 409 в GlobalExceptionHandler
            var deleted = await _repository.DeleteAsync(id);

            return deleted ? NoContent() : NotFound();
        }
    }
}