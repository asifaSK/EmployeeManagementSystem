using EmployeeManagement.API.DTOs.Department;
using EmployeeManagement.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeManagement.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        // GET: api/Department
        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments =
                await _departmentService.GetAllDepartmentsAsync();

            return Ok(departments);
        }

        // GET: api/Department/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var department =
                await _departmentService.GetDepartmentByIdAsync(id);

            if (department == null)
                return NotFound(new { message = "Department not found." });

            return Ok(department);
        }

        // POST: api/Department
        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateDepartment(
            CreateDepartmentDto dto)
        {
            var department =
                await _departmentService.CreateDepartmentAsync(dto);

            return CreatedAtAction(
                nameof(GetDepartmentById),
                new { id = department.DepartmentId },
                department);
        }

        // PUT: api/Department/1
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(
            int id,
            UpdateDepartmentDto dto)
        {
            var department =
                await _departmentService.UpdateDepartmentAsync(id, dto);

            if (department == null)
                return NotFound(new { message = "Department not found." });

            return Ok(department);
        }

        // DELETE: api/Department/1
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                var result = await _departmentService.DeleteDepartmentAsync(id);

                if (!result)
                    return NotFound(new
                    {
                        message = "Department not found."
                    });

                return Ok(new
                {
                    message = "Department deleted successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
