using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmployeeManagement.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeServicee _employeeService;
        private readonly IWebHostEnvironment _webHost;
        public EmployeeController(IEmployeeServicee employeeService, IWebHostEnvironment webHost)
        {
            _employeeService = employeeService;
            _webHost = webHost;
        }
        // GET: api/Employee
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();

            return Ok(employees);
        }
        // GET: api/Employee/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found."
                });
            }

            return Ok(employee);
        }

        [HttpGet("{id}/history")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetEmployeeHistory(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound(new { message = "Employee not found." });

            var history = await _employeeService.GetEmployeeHistoryAsync(id);

            return Ok(history);
        }
        // POST: api/Employee
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeDto dto)
        {
            try
            {

                //var employee = await _employeeService.CreateEmployeeAsync(dto);
                var changedBy = User.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";

                var employee = await _employeeService.CreateEmployeeAsync(dto, changedBy);

                return CreatedAtAction(
                    nameof(GetEmployeeById),
                    new { id = employee.EmployeeId },
                    employee);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        // PUT: api/Employee/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeDto dto)
        {
            try
            {
                //var employee = await _employeeService.UpdateEmployeeAsync(id, dto);
                var changedBy = User.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";

                var employee = await _employeeService.UpdateEmployeeAsync(id, dto, changedBy);

                if (employee == null)
                {
                    return NotFound(new
                    {
                        message = "Employee not found."
                    });
                }

                return Ok(employee);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        // DELETE: api/Employee/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _employeeService.DeleteEmployeeAsync(id);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Employee not found."
                });
            }

            return Ok(new
            {
                message = "Employee deleted successfully."
            });
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchEmployees([FromQuery] EmployeeQueryParametersDto parameters)
        {
            var employees = await _employeeService.SearchEmployeesAsync(parameters);

            return Ok(employees);
        }
        // POST: api/Employee/5/upload-photo
        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/upload-photo")]
        public async Task<IActionResult> UploadEmployeePhoto( int id, IFormFile file)
        {
            // 1. Check whether a file was selected
            if (file == null || file.Length == 0)
            {
                return BadRequest(new
                {
                    message = "Please select an image."
                });
            }

            // 2. Validate file size (maximum 2 MB)
            if (file.Length > 2 * 1024 * 1024)
            {
                return BadRequest(new
                {
                    message = "Image size cannot exceed 2 MB."
                });
            }

            // 3. Validate image extension
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new
                {
                    message = "Only JPG, JPEG and PNG images are allowed."
                });
            }

            // 4. Check whether employee exists
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found."
                });
            }

            // 5. Create upload directory
            var uploadFolder = Path.Combine(
                _webHost.WebRootPath ?? Path.Combine(_webHost.ContentRootPath, "wwwroot"),
                "uploads",
                "employees");

            Directory.CreateDirectory(uploadFolder);

            // 6. Generate a unique file name
            var fileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(uploadFolder, fileName);

            // 7. Save image
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 8. Return the saved image path
            var photoPath = $"/uploads/employees/{fileName}";

            // Save photo path in SQL Server
            var updated = await _employeeService.UpdateEmployeePhotoAsync(
                id,
                photoPath);

            if (!updated)
            {
                System.IO.File.Delete(filePath);

                return NotFound(new
                {
                    message = "Employee not found."
                });
            }

            return Ok(new
            {
                message = "Employee photo uploaded successfully.",
                photoPath
            });
        }

        [HttpGet("export/excel")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportEmployeesToExcel()
        {
            var fileContent = await _employeeService.ExportEmployeesToExcelAsync();

            return File(
                fileContent,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Employees.xlsx"
            );
        }

        [HttpGet("export/pdf")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportEmployeesToPdf()
        {
            var fileContent = await _employeeService.ExportEmployeesToPdfAsync();

            return File(
                fileContent,
                "application/pdf",
                "Employees.pdf"
            );
        }
    }
}
