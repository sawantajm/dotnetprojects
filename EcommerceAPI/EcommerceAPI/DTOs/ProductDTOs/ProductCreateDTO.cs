using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;
namespace EcommerceAPI.DTOs.ProductDTOs
{
    public class ProductCreateDTO
    {
        [Required(ErrorMessage ="Product id is required..")]
        public int productId { get; set; }
        [Required(ErrorMessage ="Product name is Required..")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Product description is Required..")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Product price is Required..")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Product Quantity is Required..")]
        public int StockQuantity { get; set; }
        [Url(ErrorMessage = "Please enter a valid URL for the product image..")]
        public string ImageUrl { get; set; }

        [Required(ErrorMessage = "Discountpercentage is required..")]
        public int Discountpercentage { get; set; }
        [Required(ErrorMessage ="Category Id is required..")]
        public int CategoryId { get; set; }



    }
}
