using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace EcommerceAPI.Models
{
    [Index(nameof(Name), Name = "IX_Name_Unique", IsUnique = true)]
    public class Category
    {
      
        public int Id { get; set; }
        [Required(ErrorMessage = "Category Name is required.")]
        public string Name { get; set; }
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; }

        public bool IsActive { get; set; } 
        public ICollection<Product> Products { get; set; }
    }
}
