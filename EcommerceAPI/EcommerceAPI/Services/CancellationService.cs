using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.CancellationDTOs;
using EcommerceAPI.Services.Iservices;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services
{
    public class CancellationService : ICancellationService
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        public CancellationService( ApplicationDbContext context , EmailService emailService)
        {
                _context = context;
            _emailService = emailService;
        }

        public async Task<ApiResponse<List<CancellationResponseDTO>>> GetAllCancellationsAsync()
        {
            try
            {
                var response = await _context.Cancellations
                                            .AsNoTracking()
                                            .Include(c => c.Order)
                                            .ToListAsync();

                if (response == null)
                {
                    return new ApiResponse<List<CancellationResponseDTO>>(400, $"There is no any canclled order.");
                }
                var CancelationList = response.Select(c => new CancellationResponseDTO
                {
                    Id = c.Id,
                    OrderId = c.OrderId,
                    Reason = c.Reason,
                    Status = c.Status,
                    RequestedAt = c.RequestedAt,
                    ProcessedAt = c.ProcessedAt,
                    ProcessedBy = c.ProcessedBy,
                    OrderAmount = c.OrderAmount,
                    CancellationCharges = c.CancellationCharges,
                    Remarks = c.Remarks,
                }).ToList();

                return new ApiResponse<List<CancellationResponseDTO>>(200, CancelationList);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<CancellationResponseDTO>>(500, $"An error occurred while retrieving cancellations: {ex.Message}");
            }
               

        }

        public Task<ApiResponse<CancellationResponseDTO>> GetCancellationByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResponse<CancellationResponseDTO>> RequestCancellationAsync(CancellationRequestDTO cancellationRequest)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResponse<ConfirmationResponseDTO>> UpdateCancellationStatusAsync(CancellationStatusUpdateDTO statusUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
