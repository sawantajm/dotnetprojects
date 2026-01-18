using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.ProductDTOs;
using EcommerceAPI.Services.Iservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost("CreateProduct")]
        public async Task<ActionResult<ApiResponse<ProductResponseDTO>>> CreateProduct([FromBody] ProductCreateDTO productDto)
        {
            var response = await _productService.CreateProductAsync(productDto);
            if (response.StatusCode == 200)
            {
                return Ok(response); // Return the ApiResponse<ProductResponseDTO> directly
            }
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetAllProduct")]
        public async Task<ActionResult<ApiResponse<List<ProductResponseDTO>>>> GetAllProduct(int pageid, int pagesize)
        {
            var response = await _productService.GetAllProductsAsync();
            var pagedData = response.Data
                .Skip((pageid - 1) * pagesize)
                .Take(pagesize)
                .ToList();

            if (response.StatusCode == 200)
            {
                var pagedResponse = new ApiResponse<List<ProductResponseDTO>>
                {
                    StatusCode = 200,
                    Success = true,
                    Data = pagedData,
                    Errors = null
                };
                return Ok(pagedResponse);
            }

            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("Updateproduct/{id}")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>> Updateproduct(int id, [FromBody] ProductUpdateDTO productDto)
        {
            var response = await _productService.UpdateprodcutAsync(id, productDto);
            if (response.StatusCode == 200)
            {
                return Ok(response); // Return the ApiResponse<ConfirmationResponseDTO> directly
            }
            return StatusCode(response.StatusCode, response);
        }
        [HttpGet("GetPropoductById/{Productid}")]
        public async Task<ActionResult<ApiResponse<List<ProductResponseDTO>>>> GetProductById(int Productid)
        {
            var response = await _productService.GetProductByIdAsync(Productid);
            if (response.StatusCode == 200)
            {
                return Ok(response); // Return the ApiResponse<ConfirmationResponseDTO> directly
            }
            return StatusCode(response.StatusCode, response);
        }

    }
}
