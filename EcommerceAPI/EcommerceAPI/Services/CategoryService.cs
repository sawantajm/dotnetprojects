using System.Linq;
using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.CategoryDTOs;
using EcommerceAPI.Models;
using EcommerceAPI.Services.Iservices;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ApiResponse<CategoryResponseDTO>> CreateCategoryAsync(CategoryCreateDTO categoryCreateDTO)
        {
            try
            {
                
               if (await _context.Categories.AnyAsync(c => c.Name.ToLower() == categoryCreateDTO.Name.ToLower()))
                {
                    return new ApiResponse<CategoryResponseDTO>(400, $"Category {categoryCreateDTO.Name} already exists.");
                }
               var category = new Category
               {
                   Name = categoryCreateDTO.Name,
                   Description = categoryCreateDTO.Description
               };
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                var _Catresponse = new CategoryResponseDTO
                {
                    id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    IsActive =category.IsActive

                };
                return new ApiResponse<CategoryResponseDTO>(200, _Catresponse);


            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryResponseDTO>(500, $"An error occurred while creating the category: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ConfirmationResponseDTO>> DeleteCategoryAsync(int categoryId)
        {
            try
            {
                var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == categoryId);
                if (category == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, $"Category with Id {categoryId} does not exist.");
                }

                category.IsActive = false;
                await _context.SaveChangesAsync();

                return new ApiResponse<ConfirmationResponseDTO>(200, "Category deleted successfully.");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An error occurred while deleting the category: {ex.Message}");

            }

        }
        public async Task<ApiResponse<List<CategoryResponseDTO>>> GetAllCategoriesAsync()
        {
            try
            {
                var categories = await _context.Categories
                    .AsNoTracking()
                    .Select(c => new CategoryResponseDTO
                    {
                        id = c.Id,
                        Name = c.Name,
                        Description = c.Description,
                        IsActive = c.IsActive
                    })
                    .ToListAsync();

                return new ApiResponse<List<CategoryResponseDTO>>(200, categories);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<CategoryResponseDTO>>(500, $"An error occurred while retrieving categories: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CategoryResponseDTO>> GetCategoryByIdAsync(int categoryId)
        {
            try
            {
                var _category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == categoryId);
                if (_category == null)
                {
                    return new ApiResponse<CategoryResponseDTO>(404, $"Category with Id {categoryId} does not exist.");
                }
                var categoryResponse = new CategoryResponseDTO
                {
                    id = _category.Id,
                    Name = _category.Name,
                    Description = _category.Description,
                    IsActive = _category.IsActive
                };
                return new ApiResponse<CategoryResponseDTO>(200, categoryResponse);
            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryResponseDTO>(500, $"An error occurred while retrieving the category: {ex.Message}");
            }
            
        }

        public async Task<bool> IsCategoryExist(int categoryId)
        {
            try
            {
                // Await the asynchronous operation and check if the result is not null  
                return await _context.Categories.FirstOrDefaultAsync(c => c.Id == categoryId) != null;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<ApiResponse<ConfirmationResponseDTO>> UpdateCategoryAsync(int id,CategoryUpdateDTO categoryUpdateDTO)
        {
            try
            {
                var _category = await _context.Categories.FindAsync(id);
                if (_category == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, $"Category with Id {categoryUpdateDTO.Name} does not exist.");
                }


                _category.Name = categoryUpdateDTO.Name;
                _category.Description = categoryUpdateDTO.Description;
                _category.IsActive = categoryUpdateDTO.IsActive;
                await _context.SaveChangesAsync();
                return new ApiResponse<ConfirmationResponseDTO>(200, "Category updated successfully.");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An error occurred while updating the category: {ex.Message}");
            }
              
        }
    }
}
