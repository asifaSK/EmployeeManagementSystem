using EmployeeManagement.API.DTOs.Department;

namespace EmployeeManagement.API.Services
{
    public interface IDepartmentService
    {
        // Get all departments
        Task<IEnumerable<DepartmentResponseDto>> GetAllDepartmentsAsync();

        // Get department by ID
        Task<DepartmentResponseDto?> GetDepartmentByIdAsync(int id);

        // Create department
        Task<DepartmentResponseDto> CreateDepartmentAsync(
            CreateDepartmentDto dto);

        // Update department
        Task<DepartmentResponseDto?> UpdateDepartmentAsync(
            int id,
            UpdateDepartmentDto dto);

        // Delete department
        Task<bool> DeleteDepartmentAsync(int id);
    }
}
