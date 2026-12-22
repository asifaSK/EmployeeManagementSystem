using EmployeeManagement.API.DTOs.Designation;

namespace EmployeeManagement.API.Services
{
    public interface IDesignationService
    {
        // Get all designations
        Task<IEnumerable<DesignationResponse>>
            GetAllDesignationsAsync();

        // Get designation by ID
        Task<DesignationResponse?>
            GetDesignationByIdAsync(int id);

        // Create designation
        Task<DesignationResponse>
            CreateDesignationAsync(CreateDesignationDto dto);

        // Update designation
        Task<DesignationResponse?>
            UpdateDesignationAsync(int id, UpdateDesignationDto dto);

        // Delete designation
        Task<bool> DeleteDesignationAsync(int id);
    }
}
