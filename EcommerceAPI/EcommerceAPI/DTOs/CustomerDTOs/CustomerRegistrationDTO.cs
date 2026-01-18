using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOs.CustomerDTOs
{
    public class CustomerRegistrationDTO
    {
        [Required(ErrorMessage ="First Name is Required")]
        [MinLength (2,ErrorMessage = "First Name Must be at least 2 characters")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Last Name is Required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone Number is Required")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage = "Date of Birth is Required")]
        public DateTime DateOfBirth { get; set; }
        [Required(ErrorMessage = "Password is Required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; }
    }
}
