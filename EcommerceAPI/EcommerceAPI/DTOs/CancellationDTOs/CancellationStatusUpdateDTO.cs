using System.ComponentModel.DataAnnotations;
using EcommerceAPI.Models;
namespace EcommerceAPI.DTOs.CancellationDTOs
{
    public class CancellationStatusUpdateDTO
    {
        [Required(ErrorMessage = "Cancellation id is required.")]
        public int CancelCancellationId { get; set; }
        [Required]
        public CancellationStatus Status { get; set; }

        [Required]
        public int? ProcessedBy { get; set; }
        [Required]
        [Range(0, double.MaxValue, ErrorMessage ="charges should not be negative")]
        public decimal? CancellationCharges { get; set; }
        [StringLength(500 , ErrorMessage ="Remark can not exceed 500 characters")]
        public string Remark { get; set; }



    }
}
