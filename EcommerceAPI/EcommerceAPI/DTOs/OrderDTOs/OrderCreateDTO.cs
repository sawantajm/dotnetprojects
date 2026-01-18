using System.ComponentModel.DataAnnotations;
namespace EcommerceAPI.DTOs.OrderDTOs
{
    public class OrderCreateDTO
    {
        [Required(ErrorMessage =" Customer id is required..")]
        public int CustomerId { get; set; }

        [Required (ErrorMessage ="Billing Address id is required.")]
        public int BillingAddressId { get; set; }

        [Required(ErrorMessage ="Shipping Address id required.")]
        public int ShippingAddressId { get; set; }

        [Required(ErrorMessage ="At least one order Item is required.")]
        [MinLength(1, ErrorMessage ="At least one Order item is required.")]
        public List<OrderItemCreateDTO> OrderItems { get; set; }


    }
}
