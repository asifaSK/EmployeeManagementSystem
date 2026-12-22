using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs.Department;
using EmployeeManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Services
{
    public class DepartmentService :IDepartmentService
    {
        private readonly ApplicationDbContext _context;

        public DepartmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Get all departments
        public async Task<IEnumerable<DepartmentResponseDto>>
            GetAllDepartmentsAsync()
        {
            return await _context.Departments
                .Select(d => new DepartmentResponseDto
                {
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.DepartmentName,
                    Description = d.Description
                })
                .ToListAsync();
        }

        // 2. Get department by ID
        public async Task<DepartmentResponseDto?>
            GetDepartmentByIdAsync(int id)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (department == null)
                return null;

            return new DepartmentResponseDto
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                Description = department.Description
            };
        }

        // 3. Create department
        public async Task<DepartmentResponseDto>
            CreateDepartmentAsync(CreateDepartmentDto dto)
        {
            var department = new Department
            {
                DepartmentName = dto.DepartmentName,
                Description = dto.Description
            };

            _context.Departments.Add(department);

            await _context.SaveChangesAsync();

            return new DepartmentResponseDto
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                Description = department.Description
            };
        }

        // 4. Update department
        public async Task<DepartmentResponseDto?>
            UpdateDepartmentAsync(int id, UpdateDepartmentDto dto)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (department == null)
                return null;

            department.DepartmentName = dto.DepartmentName;
            department.Description = dto.Description;

            await _context.SaveChangesAsync();

            return new DepartmentResponseDto
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                Description = department.Description
            };
        }

        // 5. Delete department
        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var department = await _context.Departments
        .FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (department == null)
                return false;

            // Check whether employees belong to this department
            bool hasEmployees = await _context.Employees
                .AnyAsync(e => e.DepartmentId == id);

            if (hasEmployees)
                throw new InvalidOperationException(
                    "Cannot delete this department because employees are assigned to it.");

            _context.Departments.Remove(department);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
