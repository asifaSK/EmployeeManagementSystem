using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly ApplicationDbContext _context;

        public AttendanceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AttendanceResponseDto> CheckInAsync(int employeeId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            bool alreadyCheckedIn = await _context.Attendances
                .AnyAsync(a =>
                    a.EmployeeId == employeeId &&
                    a.AttendanceDate == today);

            if (alreadyCheckedIn)
            {
                throw new InvalidOperationException(
                    "You have already checked in today.");
            }

            var attendance = new Attendance
            {
                EmployeeId = employeeId,
                AttendanceDate = today,
                CheckInTimeUtc = DateTime.UtcNow
            };

            _context.Attendances.Add(attendance);

            await _context.SaveChangesAsync();

            return await GetAttendanceResponseAsync(attendance.AttendanceId);
        }

        public async Task<AttendanceResponseDto> CheckOutAsync(int employeeId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a =>
                    a.EmployeeId == employeeId &&
                    a.AttendanceDate == today);

            if (attendance == null)
            {
                throw new InvalidOperationException(
                    "You must check in before checking out.");
            }

            if (attendance.CheckOutTimeUtc.HasValue)
            {
                throw new InvalidOperationException(
                    "You have already checked out today.");
            }

            attendance.CheckOutTimeUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetAttendanceResponseAsync(attendance.AttendanceId);
        }

        public async Task<List<AttendanceResponseDto>> GetMyAttendanceAsync(
            int employeeId)
        {
            return await _context.Attendances
                .Where(a => a.EmployeeId == employeeId)
                .OrderByDescending(a => a.AttendanceDate)
                .Select(a => new AttendanceResponseDto
                {
                    AttendanceId = a.AttendanceId,
                    EmployeeId = a.EmployeeId,
                    EmployeeName = a.Employee.FirstName + " " + a.Employee.LastName,
                    AttendanceDate = a.AttendanceDate,
                    CheckInTimeUtc = a.CheckInTimeUtc,
                    CheckOutTimeUtc = a.CheckOutTimeUtc
                })
                .ToListAsync();
        }

        public async Task<List<AttendanceResponseDto>> GetAllAttendanceAsync(
            DateOnly? date)
        {
            var query = _context.Attendances.AsQueryable();

            if (date.HasValue)
            {
                query = query.Where(a => a.AttendanceDate == date.Value);
            }

            return await query
                .OrderByDescending(a => a.AttendanceDate)
                .ThenBy(a => a.Employee.FirstName)
                .Select(a => new AttendanceResponseDto
                {
                    AttendanceId = a.AttendanceId,
                    EmployeeId = a.EmployeeId,
                    EmployeeName = a.Employee.FirstName + " " + a.Employee.LastName,
                    AttendanceDate = a.AttendanceDate,
                    CheckInTimeUtc = a.CheckInTimeUtc,
                    CheckOutTimeUtc = a.CheckOutTimeUtc
                })
                .ToListAsync();
        }

        private async Task<AttendanceResponseDto> GetAttendanceResponseAsync(
            int attendanceId)
        {
            return await _context.Attendances
                .Where(a => a.AttendanceId == attendanceId)
                .Select(a => new AttendanceResponseDto
                {
                    AttendanceId = a.AttendanceId,
                    EmployeeId = a.EmployeeId,
                    EmployeeName = a.Employee.FirstName + " " + a.Employee.LastName,
                    AttendanceDate = a.AttendanceDate,
                    CheckInTimeUtc = a.CheckInTimeUtc,
                    CheckOutTimeUtc = a.CheckOutTimeUtc
                })
                .FirstAsync();
        }
    }
}
