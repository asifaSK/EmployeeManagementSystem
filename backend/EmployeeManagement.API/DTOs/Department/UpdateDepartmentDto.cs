using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs.Department
{
    public class UpdateDepartmentDto
    {
        [Required]
        [MaxLength(100)]
        public string DepartmentName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }
    }
}
