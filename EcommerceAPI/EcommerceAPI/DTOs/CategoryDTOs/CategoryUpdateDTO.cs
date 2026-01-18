using System.ComponentModel.DataAnnotations;
namespace EcommerceAPI.DTOs.CategoryDTOs
{
    public class CategoryUpdateDTO
    {
        [Required(ErrorMessage ="CategoryId is required.")]
        public int Id { get; set; }
        [Required (ErrorMessage =" Name is Required.")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Description is required..")]
        [StringLength(500, ErrorMessage ="Character should not exceed 500 character")]
        public string Description { get; set; }
        public bool IsActive { get; set; }
       

    }
}
