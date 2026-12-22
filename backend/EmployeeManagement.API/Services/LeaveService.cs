using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs.Leave;
using EmployeeManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ApplicationDbContext _context;

        public LeaveService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Employee submits a leave request
        public async Task<LeaveRequestResponseDto> CreateLeaveRequestAsync(
            int employeeId,
            CreateLeaveRequestDto dto)
        {
            if (dto.EndDate < dto.StartDate)
            {
                throw new ArgumentException(
                    "End date cannot be earlier than start date.");
            }

            if (string.IsNullOrWhiteSpace(dto.Reason))
            {
                throw new ArgumentException(
                    "Leave reason is required.");
            }

            var employeeExists = await _context.Employees
                .AnyAsync(e => e.EmployeeId == employeeId);

            if (!employeeExists)
            {
                throw new KeyNotFoundException(
                    "Employee not found.");
            }

            // Prevent overlapping pending or approved leave requests
            var hasOverlap = await _context.LeaveRequests
                .AnyAsync(l =>
                    l.EmployeeId == employeeId &&
                    (l.Status == "Pending" || l.Status == "Approved") &&
                    l.StartDate <= dto.EndDate &&
                    l.EndDate >= dto.StartDate);

            if (hasOverlap)
            {
                throw new InvalidOperationException(
                    "You already have a pending or approved leave request for these dates.");
            }

            var leaveRequest = new LeaveRequest
            {
                EmployeeId = employeeId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Reason = dto.Reason.Trim(),
                Status = "Pending",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.LeaveRequests.Add(leaveRequest);

            await _context.SaveChangesAsync();

            return await GetLeaveResponseAsync(
                leaveRequest.LeaveRequestId);
        }

        // Employee views their own leave requests
        public async Task<List<LeaveRequestResponseDto>>
            GetMyLeaveRequestsAsync(int employeeId)
        {
            return await _context.LeaveRequests
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.CreatedAtUtc)
                .Select(l => new LeaveRequestResponseDto
                {
                    LeaveRequestId = l.LeaveRequestId,
                    EmployeeId = l.EmployeeId,
                    EmployeeName = l.Employee.FirstName + " " +
                                   l.Employee.LastName,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    Reason = l.Reason,
                    Status = l.Status,
                    AdminComments = l.AdminComments,
                    CreatedAtUtc = l.CreatedAtUtc
                })
                .ToListAsync();
        }

        // Admin views all leave requests
        public async Task<List<LeaveRequestResponseDto>>
            GetAllLeaveRequestsAsync()
        {
            return await _context.LeaveRequests
                .OrderByDescending(l => l.CreatedAtUtc)
                .Select(l => new LeaveRequestResponseDto
                {
                    LeaveRequestId = l.LeaveRequestId,
                    EmployeeId = l.EmployeeId,
                    EmployeeName = l.Employee.FirstName + " " +
                                   l.Employee.LastName,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    Reason = l.Reason,
                    Status = l.Status,
                    AdminComments = l.AdminComments,
                    CreatedAtUtc = l.CreatedAtUtc
                })
                .ToListAsync();
        }

        // Admin approves or rejects a leave request
        public async Task<LeaveRequestResponseDto> UpdateLeaveStatusAsync(
            int leaveRequestId,
            UpdateLeaveStatusDto dto)
        {
            var leaveRequest = await _context.LeaveRequests
                .FirstOrDefaultAsync(l =>
                    l.LeaveRequestId == leaveRequestId);

            if (leaveRequest == null)
            {
                throw new KeyNotFoundException(
                    "Leave request not found.");
            }

            if (leaveRequest.Status != "Pending")
            {
                throw new InvalidOperationException(
                    "Only pending leave requests can be updated.");
            }

            if (dto.Status != "Approved" &&
                dto.Status != "Rejected")
            {
                throw new ArgumentException(
                    "Status must be Approved or Rejected.");
            }

            leaveRequest.Status = dto.Status;
            leaveRequest.AdminComments =
                string.IsNullOrWhiteSpace(dto.AdminComments)
                    ? null
                    : dto.AdminComments.Trim();

            await _context.SaveChangesAsync();

            return await GetLeaveResponseAsync(leaveRequestId);
        }

        // Reusable response mapping
        private async Task<LeaveRequestResponseDto>
            GetLeaveResponseAsync(int leaveRequestId)
        {
            return await _context.LeaveRequests
                .Where(l => l.LeaveRequestId == leaveRequestId)
                .Select(l => new LeaveRequestResponseDto
                {
                    LeaveRequestId = l.LeaveRequestId,
                    EmployeeId = l.EmployeeId,
                    EmployeeName = l.Employee.FirstName + " " +
                                   l.Employee.LastName,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    Reason = l.Reason,
                    Status = l.Status,
                    AdminComments = l.AdminComments,
                    CreatedAtUtc = l.CreatedAtUtc
                })
                .FirstAsync();
        }
    }
}
