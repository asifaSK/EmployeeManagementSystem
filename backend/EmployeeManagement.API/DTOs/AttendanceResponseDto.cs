namespace EmployeeManagement.API.DTOs
{
    public class AttendanceResponseDto
    {
        public int AttendanceId { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public DateOnly AttendanceDate { get; set; }

        public DateTime CheckInTimeUtc { get; set; }

        public DateTime? CheckOutTimeUtc { get; set; }
    }
}
