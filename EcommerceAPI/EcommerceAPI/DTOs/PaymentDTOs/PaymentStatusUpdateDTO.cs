using System.ComponentModel.DataAnnotations;
using EcommerceAPI.Models;
namespace EcommerceAPI.DTOs.PaymentDTOs
{
    public class PaymentStatusUpdateDTO
    {
        [Required(ErrorMessage ="PaymentId is required.")]
        public int PaymentId { get; set; }
        public string? TransactionId { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public PaymentStatus Status { get; set; }

    }
}
