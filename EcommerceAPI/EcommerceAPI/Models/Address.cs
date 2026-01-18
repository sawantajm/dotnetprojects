using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Models
{
    public class Address
    {
       public int Id { get; set; }
        [Required]
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }
        [Required(ErrorMessage ="Address Line Is Required..")]
        [StringLength(100, ErrorMessage = "Address Line 1 cannot exceed 100 characters.")]
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        [Required(ErrorMessage ="City is Required..")]
        public string City { get; set; }
        [Required(ErrorMessage ="State Is Required..")]
         public string State { get; set; }
        [Required(ErrorMessage ="PostalCode Is Required..")]
        public string PostalCode { get; set; }
        public string Country { get; set; }

    }
}
