using EmployeeManagement.API.DTOs;

namespace EmployeeManagement.API.Services
{
    public interface IEmployeeServicee
    {
        Task<List<EmployeeResponseDto>> GetAllEmployeesAsync();
        Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id);
        //Task<EmployeeResponseDto> CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto);
        //Task<EmployeeResponseDto?> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateEmployeeDto);
        Task<EmployeeResponseDto> CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto, string changedBy);
        Task<EmployeeResponseDto?> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateEmployeeDto, string changedBy);
        Task<bool> DeleteEmployeeAsync(int id);
        Task<PagedResponseDto<EmployeeResponseDto>> SearchEmployeesAsync(EmployeeQueryParametersDto parameters);
        Task<bool> UpdateEmployeePhotoAsync(int id, string photoPath);
        Task<List<EmployeeHistoryResponseDto>> GetEmployeeHistoryAsync(int employeeId);
        Task<byte[]> ExportEmployeesToExcelAsync();
        Task<byte[]> ExportEmployeesToPdfAsync();
    }
}
