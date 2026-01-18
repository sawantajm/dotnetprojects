
using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOs.AddressDTOs
{
    public class AddressCreateDTO
    {
        [Required(ErrorMessage="Customer Id is required.")]
        public int CustomerId { get; set; }
        [Required (ErrorMessage ="Address Line 1 is required.")]
        public string AddressLine1 { get; set; }

        public string AddressLine2 { get; set; }

        [Required (ErrorMessage ="City is Required.")]
        public string City { get; set; }
        [Required (ErrorMessage ="State is required")]
        public string state { get; set; }

        [Required (ErrorMessage ="Postal Code is required")]
        [RegularExpression(@"^\d{4,6}$", ErrorMessage ="Invalid Postal Code.")]
        public string PostalCode { get; set; }

        [Required(ErrorMessage ="Country is required.")]
        public string Country { get; set; }


    }
}
