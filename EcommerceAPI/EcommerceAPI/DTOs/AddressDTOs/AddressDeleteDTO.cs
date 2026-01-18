using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOs.AddressDTOs
{
    public class AddressDeleteDTO
    {
        [Required(ErrorMessage ="AddressId is required.")]
        public int AddressId { get; set; }
        [Required(ErrorMessage ="CustomerId is required.")]
         public int CutomerId { get; set; }
    }
}
