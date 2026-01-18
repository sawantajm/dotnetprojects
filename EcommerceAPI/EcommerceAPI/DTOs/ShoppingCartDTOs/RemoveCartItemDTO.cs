using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOs.ShoppingCartDTOs
{
    public class RemoveCartItemDTO
    {
        [Required(ErrorMessage = "CutomerId is required..")]
        public int CustomerId { get; set; }
        [Required(ErrorMessage = "CartItem Id is required.")]
        public int CartItemId { get; set; }
    }
}
