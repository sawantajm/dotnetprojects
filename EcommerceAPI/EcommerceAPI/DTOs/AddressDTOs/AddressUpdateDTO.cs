using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOs.AddressDTOs
{
    public class AddressUpdateDTO
    {
        [Required (ErrorMessage = "AddressId is required.")]
        public int AddressId { get; set; }
        [Required(ErrorMessage ="Customerid is required.")]
        public int CutomerId { get; set; }
        [Required(ErrorMessage ="AddressLine1 is required.")]
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        [Required(ErrorMessage = "City is required.")]
         public string city { get; set; }
        [Required(ErrorMessage = "State is required.")]
        public string state { get; set; }
        [Required(ErrorMessage = "PostalCode is required.")]
        [RegularExpression(@"^\d{4,6}$",ErrorMessage ="Invalid Post Code.")]
           public string PostalCode { get; set; }
        [Required(ErrorMessage = "Country is required.")]
        public string Country { get; set; }

    }
}
