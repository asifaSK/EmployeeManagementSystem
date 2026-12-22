using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs.Designation
{
    public class UpdateDesignationDto
    {
        [Required]
        [MaxLength(100)]
        public string DesignationName { get; set; } = string.Empty;
    }
}
