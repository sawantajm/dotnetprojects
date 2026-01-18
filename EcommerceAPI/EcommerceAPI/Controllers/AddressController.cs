using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.AddressDTOs;
using EcommerceAPI.Services.Iservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
       private readonly IAddressService _addressService;
        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;

        }
        [HttpPost("CreateAddress")]
        public async Task<ActionResult<ApiResponse<AddressResponseDTO>>> CreateAddress([FromBody] AddressCreateDTO addressCreateDTO)
        {
            var response = await _addressService.CreateAddressAsync(addressCreateDTO);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }
        [HttpGet("GetAddresssBYId/{id}")]
        public async Task<ActionResult<ApiResponse<AddressResponseDTO>>> GetAddressById([FromRoute] int id)
        {
            var response = await _addressService.GetAddressByIdAsync(id);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }

        [HttpPut("UpdateAddress")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>> UpdateAddress([FromBody] AddressUpdateDTO addressUpdateDTO)
        {
            var response = await _addressService.UpdateAddressAsync(addressUpdateDTO);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }
        [HttpDelete("DeleteAddress")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>> DeleteAddress([FromBody] AddressDeleteDTO addressDeleteDTO)
        {
            var response = await _addressService.DeleteAddressAsync(addressDeleteDTO);
            if (response.StatusCode == 200)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(response.StatusCode, response);
            }
        }

        [HttpGet("GetAddressByCustomer/{customerId}")]
        public async Task<ActionResult<ApiResponse<AddressResponseDTO>>> GetAddressByCustomer([FromRoute] int customerId)
        {
            var response = await _addressService.GetAddressByCustomerAsync(customerId);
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
