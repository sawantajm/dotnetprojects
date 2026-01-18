using EcommerceAPI.DTOs.CancellationDTOs;
using EcommerceAPI.DTOs;

namespace EcommerceAPI.Services.Iservices
{
    public interface ICancellationService
    {
        public Task<ApiResponse<CancellationResponseDTO>> RequestCancellationAsync(CancellationRequestDTO cancellationRequest);
        public Task<ApiResponse<CancellationResponseDTO>> GetCancellationByIdAsync(int Id);
        public Task<ApiResponse<ConfirmationResponseDTO>> UpdateCancellationStatusAsync(CancellationStatusUpdateDTO statusUpdate);

        public Task<ApiResponse<List<CancellationResponseDTO>>> GetAllCancellationsAsync();
    }
}
