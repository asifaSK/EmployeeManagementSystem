using EmployeeManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        // POST: api/Attendance/check-in
        [HttpPost("check-in")]
        public async Task<IActionResult> CheckIn()
        {
            var employeeId = GetEmployeeId();

            if (employeeId == null)
            {
                return BadRequest(new
                {
                    message = "Your user account is not linked to an employee."
                });
            }

            try
            {
                var result = await _attendanceService.CheckInAsync(employeeId.Value);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // POST: api/Attendance/check-out
        [HttpPost("check-out")]
        public async Task<IActionResult> CheckOut()
        {
            var employeeId = GetEmployeeId();

            if (employeeId == null)
            {
                return BadRequest(new
                {
                    message = "Your user account is not linked to an employee."
                });
            }

            try
            {
                var result = await _attendanceService.CheckOutAsync(employeeId.Value);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // GET: api/Attendance/my
        [HttpGet("my")]
        public async Task<IActionResult> GetMyAttendance()
        {
            var employeeId = GetEmployeeId();

            if (employeeId == null)
            {
                return BadRequest(new
                {
                    message = "Your user account is not linked to an employee."
                });
            }

            var result = await _attendanceService.GetMyAttendanceAsync(employeeId.Value);

            return Ok(result);
        }

        // GET: api/Attendance?date=2026-12-16
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllAttendance(
            [FromQuery] DateOnly? date)
        {
            var result = await _attendanceService.GetAllAttendanceAsync(date);

            return Ok(result);
        }

        private int? GetEmployeeId()
        {
            var claim = User.FindFirst("EmployeeId");

            if (claim == null)
            {
                return null;
            }

            return int.TryParse(claim.Value, out int employeeId)
                ? employeeId
                : null;
        }
    }
}
