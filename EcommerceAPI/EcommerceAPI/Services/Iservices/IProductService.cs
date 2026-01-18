using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.ProductDTOs;

namespace EcommerceAPI.Services.Iservices
{
    public interface IProductService
    {
        Task<ApiResponse<ProductResponseDTO>> CreateProductAsync(ProductCreateDTO productDto);
        Task<ApiResponse<ProductResponseDTO>> GetProductByIdAsync(int productId);
        Task<ApiResponse<ConfirmationResponseDTO>> UpdateprodcutAsync(int productId, ProductUpdateDTO productDto);
        Task<ApiResponse<List<ProductResponseDTO>>> GetAllProductsAsync();
        Task<ApiResponse<ConfirmationResponseDTO>> DeleteProductAsync(int id);
    }
}
