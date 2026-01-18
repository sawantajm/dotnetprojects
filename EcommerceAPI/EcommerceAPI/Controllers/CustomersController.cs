using Azure;
using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.CustomerDTOs;
using EcommerceAPI.Services.Iservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerservices;
        private readonly ILogger<CustomersController> _logger;
        public CustomersController(ICustomerService customerService, ILogger<CustomersController> logger)
        {
            _customerservices = customerService;
            _logger = logger;
        }
        [HttpPost("RegisterCutomer")]
        public async Task<ActionResult<ApiResponse<CustomerResponseDTO>>> RegisterCutomer([FromBody] CustomerRegistrationDTO customerRegistrationDTO)
        {
            var response = await _customerservices.RegisterCustomersAsync(customerRegistrationDTO);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }

        [HttpPost("Login")]
        public async Task<ActionResult<ApiResponse<LoginResponseDTO>>> Login([FromBody] LoginDTO loginDTO)
        {
            var response = await _customerservices.LoginAsync(loginDTO);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }

        [HttpGet("GetCustomer/{id}")]
        public async Task<ActionResult<ApiResponse<CustomerResponseDTO>>> GetCustomerByID(int id)
        {
            var response = await _customerservices.GetCustomerByIDAsync(id);
            _logger.LogInformation(" Calling from GetCustomer API  | StatusCode: {StatusCode} | CustomerId: {CustomerId} | Response: {@Response}", response.StatusCode,
                   id,
        response
                );
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }

            
        }

        [HttpPut("UpdateCustomer")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>> UpdateCustomer([FromBody] CustomerUpdateDTO customerUpdateDTO)
        {
            var response = await _customerservices.UpdateCutomerByAsync(customerUpdateDTO);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }
        [HttpDelete("Deactivate/Customer/{id}")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>> DeactivateCustomer(int id)
        {
            var response = await _customerservices.DeactivateCustomerAsync(id);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }

        [HttpPost("ChangePassword")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>> ChangePassword([FromBody] ChangePasswordDTO changePasswordDTO)
        {
            var response = await _customerservices.ChangePasswordAsync(changePasswordDTO);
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
