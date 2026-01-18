using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOs.OrderDTOs
{
    public class OrderItemCreateDTO
    {
        [Required(ErrorMessage ="Product Id is required.")]
        public int ProductId { get; set; }
        [Required(ErrorMessage = "Quantity is required.")]
        public int Quantity { get; set; }
    }
}
