using System.ComponentModel.DataAnnotations;
namespace EcommerceAPI.DTOs.PaymentDTOs
{
    public class PaymentRequestDTO
    {
        [Required(ErrorMessage ="Customerid is required.")]
        public int CustomerId { get; set; }
        [Required(ErrorMessage = "Orderid is required.")]
        public int OrderId { get; set; }
        [Required(ErrorMessage ="Payment method is required.")]
        [StringLength(50)]
        public string PaymentMethod { get; set; }
        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

    }
}
