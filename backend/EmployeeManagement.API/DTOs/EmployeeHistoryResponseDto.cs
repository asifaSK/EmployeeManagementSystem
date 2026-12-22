namespace EmployeeManagement.API.DTOs
{
    public class EmployeeHistoryResponseDto
    {
        public int HistoryId { get; set; }
        public int EmployeeId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
        public DateTime ChangedAtUtc { get; set; }
    }
}
