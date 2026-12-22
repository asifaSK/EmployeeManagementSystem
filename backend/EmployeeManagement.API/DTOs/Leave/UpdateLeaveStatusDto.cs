using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.API.DTOs.Leave
{
    public class UpdateLeaveStatusDto
    {
        [Required]
        [RegularExpression("^(Approved|Rejected)$",
            ErrorMessage = "Status must be Approved or Rejected.")]
        public string Status { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? AdminComments { get; set; }
    }
}
