using EcommerceAPI.DTOs.CustomerDTOs;
using EcommerceAPI.DTOs;

namespace EcommerceAPI.Services.Iservices
{
    public interface ICustomerService
    {
        Task<ApiResponse<CustomerResponseDTO>> RegisterCustomersAsync(CustomerRegistrationDTO customerRegistration);
        Task<ApiResponse<LoginResponseDTO>> LoginAsync(LoginDTO loginDTO);
        Task<ApiResponse<CustomerResponseDTO>> GetCustomerByIDAsync(int id);
        Task<ApiResponse<ConfirmationResponseDTO>> UpdateCutomerByAsync(CustomerUpdateDTO customerUpdateDTO);
        Task<ApiResponse<ConfirmationResponseDTO>> DeactivateCustomerAsync(int customerId);
        Task<ApiResponse<ConfirmationResponseDTO>> ActivateCustomerAsync(int customerId);
        Task<ApiResponse<ConfirmationResponseDTO>> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO);
    }
}
