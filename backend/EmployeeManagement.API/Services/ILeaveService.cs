using EmployeeManagement.API.DTOs.Leave;

namespace EmployeeManagement.API.Services
{
    public interface ILeaveService
    {
        // Employee submits a leave request
        Task<LeaveRequestResponseDto> CreateLeaveRequestAsync(
            int employeeId,
            CreateLeaveRequestDto dto);

        // Employee views their own leave requests
        Task<List<LeaveRequestResponseDto>> GetMyLeaveRequestsAsync(
            int employeeId);

        // Admin views all employee leave requests
        Task<List<LeaveRequestResponseDto>> GetAllLeaveRequestsAsync();

        // Admin approves or rejects a leave request
        Task<LeaveRequestResponseDto> UpdateLeaveStatusAsync(
            int leaveRequestId,
            UpdateLeaveStatusDto dto);
    }
}
