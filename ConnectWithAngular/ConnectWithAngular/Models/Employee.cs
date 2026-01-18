using System.ComponentModel.DataAnnotations;

namespace ConnectWithAngular.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required]
        public string firstName { get; set; }
    }
}
