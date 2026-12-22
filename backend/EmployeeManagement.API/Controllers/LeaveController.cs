using EmployeeManagement.API.DTOs.Leave;
using EmployeeManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        // Employee submits a leave request
        [HttpPost]
        public async Task<IActionResult> CreateLeaveRequest(
            [FromBody] CreateLeaveRequestDto dto)
        {
            try
            {
                var employeeIdClaim =
                    User.FindFirst("EmployeeId")?.Value;

                if (!int.TryParse(employeeIdClaim, out int employeeId))
                {
                    return BadRequest(new
                    {
                        message = "Your user account is not linked to an employee."
                    });
                }

                var result =
                    await _leaveService.CreateLeaveRequestAsync(
                        employeeId, dto);

                return CreatedAtAction(
                    nameof(GetMyLeaveRequests),
                    null,
                    result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // Employee views their own leave requests
        [HttpGet("my")]
        public async Task<IActionResult> GetMyLeaveRequests()
        {
            var employeeIdClaim =
                User.FindFirst("EmployeeId")?.Value;

            if (!int.TryParse(employeeIdClaim, out int employeeId))
            {
                return BadRequest(new
                {
                    message = "Your user account is not linked to an employee."
                });
            }

            var result =
                await _leaveService.GetMyLeaveRequestsAsync(employeeId);

            return Ok(result);
        }

        // Admin views all employee leave requests
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllLeaveRequests()
        {
            var result =
                await _leaveService.GetAllLeaveRequestsAsync();

            return Ok(result);
        }

        // Admin approves or rejects a leave request
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateLeaveStatus(
            int id,
            [FromBody] UpdateLeaveStatusDto dto)
        {
            try
            {
                var result =
                    await _leaveService.UpdateLeaveStatusAsync(id, dto);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
