using Company.DAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Company.PL.Models
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }
        [Required]
        public string? Code { get; set; }
        [Required(), MaxLength(50)]
        public string? Name { get; set; }
    }
}
