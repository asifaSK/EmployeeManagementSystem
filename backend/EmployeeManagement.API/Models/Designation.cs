using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.Models
{
    public class Designation
    {
        [Key]
        public int DesignationId { get; set; }

        [Required]
        [MaxLength(100)]
        public string DesignationName { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Employee> Employees { get; set; }
            = new List<Employee>();
    }
}
