using System.Globalization;
using System.ComponentModel.DataAnnotations;


namespace EcommerceAPI.DTOs.CategoryDTOs
{
    public class CategoryCreateDTO
    {
        [Required(ErrorMessage ="Name Is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Descriptionis required")]
        [StringLength(500,ErrorMessage ="Description can not exceed 500 character")]
        public string Description { get; set; }
    }
}
