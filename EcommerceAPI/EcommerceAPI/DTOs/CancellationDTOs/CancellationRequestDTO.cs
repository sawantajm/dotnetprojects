using System.ComponentModel.DataAnnotations;
namespace EcommerceAPI.DTOs.CancellationDTOs
{
    public class CancellationRequestDTO
    {
        [Required (ErrorMessage ="Customer id is required.")]
        public int Customerid { get; set; }

        [Required(ErrorMessage ="Order id is required..")]
        public int OrderId { get; set; }
        [Required(ErrorMessage ="Please fill the Cancellation Reason..")]
        [StringLength (500,ErrorMessage="Cancelation reason can not excced 500 characters.")]
        public string Reaseon { get; set; } = string.Empty;


    }
}
