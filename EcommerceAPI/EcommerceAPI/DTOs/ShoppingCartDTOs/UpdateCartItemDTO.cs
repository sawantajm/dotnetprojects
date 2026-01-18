using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOs.ShoppingCartDTOs
{
    public class UpdateCartItemDTO
    {
        [Required(ErrorMessage ="CutomerId is required..")]
        public int CustomerId { get; set; }
      
        [Required(ErrorMessage = "CartItemId is required.")]
        public int CartItemId { get; set; }
        [Required(ErrorMessage ="Quantity is required and it should be grater than zero.")]
        public int Quantity { get; set; }

    }
}
