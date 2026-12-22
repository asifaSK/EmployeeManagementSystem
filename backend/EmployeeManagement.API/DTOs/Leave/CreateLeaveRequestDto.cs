using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs.Leave
{
    public class CreateLeaveRequestDto
    {
        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
    }
}
