using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.CategoryDTOs;

namespace EcommerceAPI.Services.Iservices
{
    public interface ICategoryService
    {
        Task<ApiResponse<CategoryResponseDTO>> CreateCategoryAsync(CategoryCreateDTO categoryCreateDTO);
        Task<ApiResponse<CategoryResponseDTO>> GetCategoryByIdAsync(int categoryId);
        Task<ApiResponse<List<CategoryResponseDTO>>> GetAllCategoriesAsync();
        Task<ApiResponse<ConfirmationResponseDTO>> UpdateCategoryAsync(int id, CategoryUpdateDTO categoryUpdateDTO);
        Task<ApiResponse<ConfirmationResponseDTO>> DeleteCategoryAsync(int categoryId);
        Task<bool> IsCategoryExist(int categoryId); // Fixed the syntax error by moving 'bool' inside the Task<>.  
    }
}
