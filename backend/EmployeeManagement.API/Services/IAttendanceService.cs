using EmployeeManagement.API.DTOs;

namespace EmployeeManagement.API.Services
{
    public interface IAttendanceService
    {
        Task<AttendanceResponseDto> CheckInAsync(int employeeId);

        Task<AttendanceResponseDto> CheckOutAsync(int employeeId);

        Task<List<AttendanceResponseDto>> GetMyAttendanceAsync(int employeeId);

        Task<List<AttendanceResponseDto>> GetAllAttendanceAsync(DateOnly? date);
    }
}
