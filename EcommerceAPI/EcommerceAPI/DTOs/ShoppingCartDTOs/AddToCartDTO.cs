using System.ComponentModel.DataAnnotations;
namespace EcommerceAPI.DTOs.ShoppingCartDTOs
{
    public class AddToCartDTO
    {
        [Required (ErrorMessage ="CustomerId is required..")]
        public int CustomerId { get; set; }
        [Required(ErrorMessage = "ProdctId is required.")]

        public int ProductId { get; set; }

        [Required (ErrorMessage ="Quantity is required.")]
        public int Quantity { get; set; }

    }
}
