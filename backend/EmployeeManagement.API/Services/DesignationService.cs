using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs.Designation;
using EmployeeManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Services
{
    public class DesignationService :IDesignationService
    {
        private readonly ApplicationDbContext _context;

        public DesignationService(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Get all designations
        public async Task<IEnumerable<DesignationResponse>>
            GetAllDesignationsAsync()
        {
            return await _context.Designations
                .Select(d => new DesignationResponse
                {
                    DesignationId = d.DesignationId,
                    DesignationName = d.DesignationName
                })
                .ToListAsync();
        }

        // 2. Get designation by ID
        public async Task<DesignationResponse?>
            GetDesignationByIdAsync(int id)
        {
            var designation = await _context.Designations
                .FirstOrDefaultAsync(d => d.DesignationId == id);

            if (designation == null)
                return null;

            return new DesignationResponse
            {
                DesignationId = designation.DesignationId,
                DesignationName = designation.DesignationName
            };
        }

        // 3. Create designation

        public async Task<DesignationResponse>
            CreateDesignationAsync(CreateDesignationDto dto)
        {
            string designationName = dto.DesignationName.Trim();

            bool exists = await _context.Designations
                .AnyAsync(d => d.DesignationName.ToLower() == designationName.ToLower());

            if (exists)
            {
                throw new InvalidOperationException(
                    "This designation already exists.");
            }

            var designation = new Designation
            {
                DesignationName = designationName
            };

            _context.Designations.Add(designation);

            await _context.SaveChangesAsync();

            return new DesignationResponse
            {
                DesignationId = designation.DesignationId,
                DesignationName = designation.DesignationName
            };
        }


        // 4. Update designation

        public async Task<DesignationResponse?>
            UpdateDesignationAsync(int id, UpdateDesignationDto dto)
        {
            var designation = await _context.Designations
                .FirstOrDefaultAsync(d => d.DesignationId == id);

            if (designation == null)
                return null;

            string designationName = dto.DesignationName.Trim();

            bool exists = await _context.Designations
                .AnyAsync(d =>
                    d.DesignationId != id &&
                    d.DesignationName.ToLower() == designationName.ToLower());

            if (exists)
            {
                throw new InvalidOperationException(
                    "This designation already exists.");
            }

            designation.DesignationName = designationName;

            await _context.SaveChangesAsync();

            return new DesignationResponse
            {
                DesignationId = designation.DesignationId,
                DesignationName = designation.DesignationName
            };
        }


        // 5. Delete designation
        public async Task<bool> DeleteDesignationAsync(int id)
        {
            var designation = await _context.Designations
                .FirstOrDefaultAsync(d => d.DesignationId == id);

            if (designation == null)
                return false;

            // Check whether employees use this designation
            bool hasEmployees = await _context.Employees
                .AnyAsync(e => e.DesignationId == id);

            if (hasEmployees)
                throw new InvalidOperationException(
                    "Cannot delete this designation because employees are assigned to it.");

            _context.Designations.Remove(designation);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
