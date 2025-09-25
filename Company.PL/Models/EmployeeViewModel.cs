using Company.DAL.Entities;
using System.ComponentModel.DataAnnotations;

namespace Company.PL.Models
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        [MaxLength(50, ErrorMessage ="Maximum Lentgh name is 50 chars")]
        [MinLength(6, ErrorMessage ="Minimum Lentgh name is 6 chars")]
        public string? Name { get; set; }
        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
        public int Age { get; set; }
        public string? Address { get; set; }
        [DataType(DataType.Currency)]
        [Range(1000, 80000, ErrorMessage = "Salary must be between 1000 and 80000")]
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public string? Email { get; set; }
        [DataType(DataType.PhoneNumber)]
        public string? PhoneNumber { get; set; }
        public DateTime HireDaate { get; set; }
        public DateTime CreationDate { get; set; } 
        public string? ImageName { get; set; }
        public IFormFile? Image { get; set; }
        public int DepartmentId { get; set; }
        public DepartmentViewModel? Department { get; set; }
    }
}
