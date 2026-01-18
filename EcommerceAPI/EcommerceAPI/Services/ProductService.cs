using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.ProductDTOs;
using EcommerceAPI.Models;
using EcommerceAPI.Services.Iservices;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services
{
    public class ProductService :IProductService
    {
        private readonly ApplicationDbContext _context;
        public ProductService(ApplicationDbContext applicationDbContext) 
        {
            _context = applicationDbContext;
        }

        public async Task<ApiResponse<ProductResponseDTO>> CreateProductAsync(ProductCreateDTO productDto)
        {
            try
            {
                var prodcut = await _context.Products.FirstOrDefaultAsync(p => p.Id == productDto.productId);
                if (prodcut != null)
                {
                    return new ApiResponse<ProductResponseDTO>(404, "Product already is present");
                }
                var newproduct = new Product
                {
                    Id = productDto.productId,
                    Name = productDto.Name,
                    Description = productDto.Description,
                    Price = productDto.Price,
                    StockQuantity = productDto.StockQuantity,
                    ImageUrl = productDto.ImageUrl,
                    DiscountPercentage = productDto.Discountpercentage,
                    CategoryId = productDto.CategoryId,
                    IsAvailable = true
                };

                _context.Products.Add(newproduct);
                await _context.SaveChangesAsync();

                var productrespose = new ProductResponseDTO
                {
                    Id = newproduct.Id,
                    Name = newproduct.Name,
                    Description = newproduct.Description,
                    Price = newproduct.Price,
                    StockQuantity = newproduct.StockQuantity,
                    ImageUrl = newproduct.ImageUrl,
                    DiscountPercentage = newproduct.DiscountPercentage,
                    CategoryId = newproduct.CategoryId,
                    IsAvailable = newproduct.IsAvailable
                };

                return new ApiResponse<ProductResponseDTO>(200, productrespose);

            }
            catch (Exception ex)
            {
                return new ApiResponse<ProductResponseDTO>(500, $"An error occurred while creating the product: {ex.Message}");


            }
        }

        public async Task<ApiResponse<ConfirmationResponseDTO>> DeleteProductAsync(int id)
        {
            try
            {
                var _isproductexists = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
                if (_isproductexists == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, "Product not found");
                }
                _context.Products.Remove(_isproductexists);
                await _context.SaveChangesAsync();
                return new ApiResponse<ConfirmationResponseDTO>(200, "Product deleted successfully");

            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An error occurred while deleting the product: {ex.Message}");
            }
               
        }

        public async Task<ApiResponse<List<ProductResponseDTO>>> GetAllProductsAsync()
        {
            try
            {
                var products = await _context.Products.AsNoTracking().ToListAsync();

                var productList = products.Select(p => new ProductResponseDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    ImageUrl = p.ImageUrl,
                    DiscountPercentage = p.DiscountPercentage,
                    CategoryId = p.CategoryId,
                    IsAvailable = p.IsAvailable
                }).ToList();

                return new ApiResponse<List<ProductResponseDTO>>(200, productList);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ProductResponseDTO>>(500, $"An error occurred while retrieving products: {ex.Message}");

            }
        }

        public async Task<ApiResponse<ProductResponseDTO>> GetProductByIdAsync(int productId)
        {
            try
            {
                var _isproductexists = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);
                if (_isproductexists == null)
                {
                    return new ApiResponse<ProductResponseDTO>(404, "Product not found");
                }
                var productrespose = new ProductResponseDTO
                {
                    Id = _isproductexists.Id,
                    Name = _isproductexists.Name,
                    Description = _isproductexists.Description,
                    Price = _isproductexists.Price,
                    StockQuantity = _isproductexists.StockQuantity,
                    ImageUrl = _isproductexists.ImageUrl,
                    DiscountPercentage = _isproductexists.DiscountPercentage,
                    CategoryId = _isproductexists.CategoryId,
                    IsAvailable = _isproductexists.IsAvailable
                };
                return new ApiResponse<ProductResponseDTO>(200, productrespose);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProductResponseDTO>(500, $"An error occurred while retrieving the product: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ConfirmationResponseDTO>> UpdateprodcutAsync(int productId, ProductUpdateDTO productDto)
        {
            try
            {
                var _isproductexists = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);
                if (_isproductexists == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, "Product not found");
                }
                _isproductexists.IsAvailable = productDto.IsAvailable;
                _context.Products.Update(_isproductexists);
                await _context.SaveChangesAsync();

                return new ApiResponse<ConfirmationResponseDTO>(200, "Product updated successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An error occurred while updating the product: {ex.Message}");
            }
        }
    }
}
