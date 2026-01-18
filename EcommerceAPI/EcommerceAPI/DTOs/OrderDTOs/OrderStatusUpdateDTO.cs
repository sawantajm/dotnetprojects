using System.ComponentModel.DataAnnotations;
using EcommerceAPI.Models;
namespace EcommerceAPI.DTOs.OrderDTOs
{
    public class OrderStatusUpdateDTO
    {
        [Required(ErrorMessage ="OrderId is required.")]
        public int OrderId { get; set; }
        [Required]
        [EnumDataTypeAttribute(typeof(OrderStatus), ErrorMessage="Invalid Order Id")]
        public OrderStatus Status { get; set; }


    }
}
