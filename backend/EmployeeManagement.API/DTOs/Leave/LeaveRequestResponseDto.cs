namespace EmployeeManagement.API.DTOs.Leave
{
    public class LeaveRequestResponseDto
    {
        public int LeaveRequestId { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string? AdminComments { get; set; }

        public DateTime CreatedAtUtc { get; set; }
    }
}
