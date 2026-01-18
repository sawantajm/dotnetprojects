using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.CategoryDTOs;
using EcommerceAPI.Services.Iservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpPost("CreateCategory")]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>> CreateCategory([FromBody] DTOs.CategoryDTOs.CategoryCreateDTO categoryCreateDTO)
        {
            var response = await _categoryService.CreateCategoryAsync(categoryCreateDTO);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }

        [HttpGet("GetCategories")]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>> GetCategories()
        {
            var response = await _categoryService.GetAllCategoriesAsync();
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }

        [HttpGet("GetCategories/{id}")]
        public async Task<ActionResult<ApiResponse<CategoryResponseDTO>>> GetCategoryById(int id)
        {
            var response = await _categoryService.GetCategoryByIdAsync(id);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }
        [HttpPut("UpdateCategory/{id}")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>> UpdateCategory( int id, [FromBody] CategoryUpdateDTO categoryUpdateDTO)
        {
            
            var response = await _categoryService.UpdateCategoryAsync(id,categoryUpdateDTO);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }

        [HttpDelete("DeleteCategory/{id}")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>> DeleteCategory(int id)
        {
            var response = await _categoryService.DeleteCategoryAsync(id);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }



    }
}
