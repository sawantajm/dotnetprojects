using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.AddressDTOs;

namespace EcommerceAPI.Services.Iservices
{
    public interface IAddressService
    {
        Task<ApiResponse<AddressResponseDTO>> GetAddressByIdAsync(int AddressId);
        Task<ApiResponse<AddressResponseDTO>> CreateAddressAsync(AddressCreateDTO addressCreateDTO);
        Task<ApiResponse<ConfirmationResponseDTO>> UpdateAddressAsync(AddressUpdateDTO addressUpdateDTO);
        Task<ApiResponse<ConfirmationResponseDTO>> DeleteAddressAsync(AddressDeleteDTO addressDeleteDTO);
        Task<ApiResponse<List<AddressResponseDTO>>> GetAddressByCustomerAsync(int CutomerId);
    }
}
