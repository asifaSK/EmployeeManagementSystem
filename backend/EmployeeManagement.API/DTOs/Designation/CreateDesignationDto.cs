using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs.Designation
{
    public class CreateDesignationDto
    {
        [Required]
        [MaxLength(100)]
        public string DesignationName { get; set; } = string.Empty;
    }
}
