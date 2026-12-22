using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.API.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        public int EmployeeId { get; set; }

        [DataType(DataType.Date)]
        public DateOnly AttendanceDate { get; set; }

        public DateTime CheckInTimeUtc { get; set; }

        public DateTime? CheckOutTimeUtc { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; } = null!;
    }
}
