using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.DTOs;
using RepositoryPattern.Models;
using RepositoryPattern.Repositories;
using RepositoryPattern.Repositories.Implementations;

namespace RepositoryPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryrepository;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(ICategoryRepository categoryrepository, ILogger<CategoriesController> logger)
        {
            _categoryrepository = categoryrepository;
            _logger = logger;
            logger.LogInformation("CategoriesController initialized.");
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryrepository.GetAllAsync();
            var CategoryDto = categories.Select(C => new CategoryDTO
            {
                Name = C.Name,
                CategoryId = C.CategoryId,
                Description = C.Description
            });
            _logger.LogInformation($" GetCategories all categories.");
            return Ok(CategoryDto);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
            {
            var categoryById = await _categoryrepository.GetByIdAsync(id);

            if (categoryById == null)
            {
                return BadRequest(" Not found");
            }
            var categoryByIdDto = new CategoryDTO
            {
                Name = categoryById.Name,
                CategoryId = categoryById.CategoryId,
                Description = categoryById.Description
            };
            _logger.LogInformation($" GetCategories all categories by id {categoryById.CategoryId} :{categoryByIdDto.CategoryId},{categoryByIdDto.Name}" );
            return Ok(categoryByIdDto);

        }

        [HttpPost]
        public async Task<IActionResult> CreateNewCategory([FromBody] CategoryDTO categoryDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("");

            }
            var category = new Category
            {
                Name = categoryDTO.Name,
                Description = categoryDTO.Description

            };
            await _categoryrepository.AddAsync(category);
            await _categoryrepository.SaveAsync();
            categoryDTO.CategoryId = category.CategoryId;
            return Ok(categoryDTO);
        }

        // for checking the global exeptionhandling from conroller without any code chnage in controller.
        [HttpGet("GlobalExptionHandling/{id}")]
        public async Task<IActionResult> GeDataForGlobalExceptionHandling(int id)
        {
            List<Category> list = new List<Category>();

            list.Add(new Category { CategoryId = 1, Name = "ABC", Description = "ABDC" });
            var cat = list.Where(c => c.CategoryId == id).First();

             return Ok(cat);
        }
    }
}
