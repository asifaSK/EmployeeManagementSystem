using ClosedXML.Excel;
using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EmployeeManagement.API.Services
{
    public class EmployeeService : IEmployeeServicee
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EmployeeService> _logger;
        public EmployeeService(ApplicationDbContext context, ILogger<EmployeeService> logger)
        {
            this._context = context;
            this._logger = logger;
        }
        public async Task<List<EmployeeResponseDto>> GetAllEmployeesAsync()
        {
            return await _context.Employees.AsNoTracking()
                .Select(e => new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    FullName = $"{e.FirstName} {e.LastName}",
                    Email = e.Email,
                    Phone = e.Phone,
                    DateOfBirth = e.DateOfBirth,
                    Gender = e.Gender,
                    Address = e.Address,
                    City = e.City,
                    State = e.State,
                    EmergencyContactNumber = e.EmergencyContactNumber,
                    ProfilePhotoPath = e.ProfilePhotoPath,
                    JoiningDate = e.JoiningDate,
                    Salary = e.Salary,
                    IsActive = e.IsActive,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.DepartmentName,
                    DesignationId = e.DesignationId,
                    DesignationName = e.Designation.DesignationName
                })
                .ToListAsync();
        }
        public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees.AsNoTracking()
                .Where(e => e.EmployeeId == id)
                .Select(e => new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    FullName = $"{e.FirstName} {e.LastName}",
                    Email = e.Email,
                    Phone = e.Phone,
                    DateOfBirth = e.DateOfBirth,
                    Gender = e.Gender,
                    Address = e.Address,
                    City = e.City,
                    State = e.State,
                    EmergencyContactNumber = e.EmergencyContactNumber,
                    ProfilePhotoPath = e.ProfilePhotoPath,
                    JoiningDate = e.JoiningDate,
                    Salary = e.Salary,
                    IsActive = e.IsActive,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.DepartmentName,
                    DesignationId = e.DesignationId,
                    DesignationName = e.Designation.DesignationName
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<EmployeeHistoryResponseDto>> GetEmployeeHistoryAsync(int employeeId)
        {
            return await _context.EmployeeHistories
                .Where(h => h.EmployeeId == employeeId)
                .OrderByDescending(h => h.ChangedAtUtc)
                .Select(h => new EmployeeHistoryResponseDto
                {
                    HistoryId = h.HistoryId,
                    EmployeeId = h.EmployeeId,
                    Action = h.Action,
                    OldValue = h.OldValue,
                    NewValue = h.NewValue,
                    ChangedBy = h.ChangedBy,
                    ChangedAtUtc = h.ChangedAtUtc
                })
                .ToListAsync();
        }
        public async Task<EmployeeResponseDto> CreateEmployeeAsync(CreateEmployeeDto dto, string changedBy)
        {
            var email = dto.Email.Trim();

            // Check duplicate email
            bool emailExists = await _context.Employees
                .AnyAsync(e => e.Email == email);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "An employee with this email already exists.");
            }

            // Check department
            bool departmentExists = await _context.Departments
                .AnyAsync(d => d.DepartmentId == dto.DepartmentId);

            if (!departmentExists)
            {
                throw new ArgumentException("Department not found.");
            }

            // Check designation
            bool designationExists = await _context.Designations
                .AnyAsync(d => d.DesignationId == dto.DesignationId);

            if (!designationExists)
            {
                throw new ArgumentException("Designation not found.");
            }

            var employee = new Employee
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = email,
                Phone = dto.Phone?.Trim(),
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender?.Trim(),
                Address = dto.Address?.Trim(),
                City = dto.City?.Trim(),
                State = dto.State?.Trim(),
                EmergencyContactNumber = dto.EmergencyContactNumber?.Trim(),
                JoiningDate = dto.JoiningDate,
                Salary = dto.Salary,
                IsActive = dto.IsActive,
                DepartmentId = dto.DepartmentId,
                DesignationId = dto.DesignationId
            };

            _context.Employees.Add(employee);

            await _context.SaveChangesAsync();
            // Record employee creation history
            var history = new EmployeeHistory
            {
                EmployeeId = employee.EmployeeId,
                Action = "Employee Created",
                OldValue = null,
                NewValue = $"{employee.FirstName} {employee.LastName}",
                ChangedBy = changedBy,
                ChangedAtUtc = DateTime.UtcNow
            };

            _context.EmployeeHistories.Add(history);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Employee created: {EmployeeId}", employee.EmployeeId);

            return (await GetEmployeeByIdAsync(employee.EmployeeId))!;
        }

        // 4. Update employee
        public async Task<EmployeeResponseDto?> UpdateEmployeeAsync( int id, UpdateEmployeeDto dto, string changedBy)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return null;
            }
            // Capture old values before updating
            var oldSalary = employee.Salary;
            var oldDepartmentId = employee.DepartmentId;
            var oldDesignationId = employee.DesignationId;
            var oldIsActive = employee.IsActive;
            var email = dto.Email.Trim();

            bool emailExists = await _context.Employees
                .AnyAsync(e => e.EmployeeId != id && e.Email == email);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "Another employee already uses this email.");
            }

            bool departmentExists = await _context.Departments
                .AnyAsync(d => d.DepartmentId == dto.DepartmentId);

            if (!departmentExists)
            {
                throw new ArgumentException("Department not found.");
            }

            bool designationExists = await _context.Designations
                .AnyAsync(d => d.DesignationId == dto.DesignationId);

            if (!designationExists)
            {
                throw new ArgumentException("Designation not found.");
            }

            var historyRecords = new List<EmployeeHistory>();

            var changedAtUtc = DateTime.UtcNow;

            if (oldSalary != dto.Salary)
            {
                historyRecords.Add(new EmployeeHistory
                {
                    EmployeeId = employee.EmployeeId,
                    Action = "Salary Changed",
                    OldValue = oldSalary.ToString(),
                    NewValue = dto.Salary.ToString(),
                    ChangedBy = changedBy,
                    ChangedAtUtc = changedAtUtc
                });
            }

            if (oldDepartmentId != dto.DepartmentId)
            {
                historyRecords.Add(new EmployeeHistory
                {
                    EmployeeId = employee.EmployeeId,
                    Action = "Department Changed",
                    OldValue = oldDepartmentId.ToString(),
                    NewValue = dto.DepartmentId.ToString(),
                    ChangedBy = changedBy,
                    ChangedAtUtc = changedAtUtc
                });
            }

            if (oldDesignationId != dto.DesignationId)
            {
                historyRecords.Add(new EmployeeHistory
                {
                    EmployeeId = employee.EmployeeId,
                    Action = "Designation Changed",
                    OldValue = oldDesignationId.ToString(),
                    NewValue = dto.DesignationId.ToString(),
                    ChangedBy = changedBy,
                    ChangedAtUtc = changedAtUtc
                });
            }

            if (oldIsActive != dto.IsActive)
            {
                historyRecords.Add(new EmployeeHistory
                {
                    EmployeeId = employee.EmployeeId,
                    Action = "Employment Status Changed",
                    OldValue = oldIsActive ? "Active" : "Inactive",
                    NewValue = dto.IsActive ? "Active" : "Inactive",
                    ChangedBy = changedBy,
                    ChangedAtUtc = changedAtUtc
                });
            }

            employee.FirstName = dto.FirstName.Trim();
            employee.LastName = dto.LastName.Trim();
            employee.Email = email;
            employee.Phone = dto.Phone?.Trim();
            employee.DateOfBirth = dto.DateOfBirth;
            employee.Gender = dto.Gender?.Trim();
            employee.Address = dto.Address?.Trim();
            employee.City = dto.City?.Trim();
            employee.State = dto.State?.Trim();
            employee.EmergencyContactNumber = dto.EmergencyContactNumber?.Trim();
            employee.JoiningDate = dto.JoiningDate;
            employee.Salary = dto.Salary;
            employee.IsActive = dto.IsActive;
            employee.DepartmentId = dto.DepartmentId;
            employee.DesignationId = dto.DesignationId;

            // Add history records only when changes exist
            if (historyRecords.Any())
            {
                _context.EmployeeHistories.AddRange(historyRecords);
            }

            await _context.SaveChangesAsync();

            return await GetEmployeeByIdAsync(id);
        }
        public async Task<bool> UpdateEmployeePhotoAsync(int id, string photoPath)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return false;
            }

            employee.ProfilePhotoPath = photoPath;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Employee photo updated: {EmployeeId}", employee.EmployeeId);

            return true;
        }
        // 5. Delete employee
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return false;
            }

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Employee deleted: {EmployeeId}", id);

            return true;
        }


        public async Task<PagedResponseDto<EmployeeResponseDto>> SearchEmployeesAsync(EmployeeQueryParametersDto parameters)
        {
            // 1. Start with all employees
            var query = _context.Employees
                .AsNoTracking()
                .AsQueryable();

            // 2. Search by name or email
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                string searchTerm = parameters.SearchTerm.Trim();

                query = query.Where(e =>
                    e.FirstName.Contains(searchTerm) ||
                    e.LastName.Contains(searchTerm) ||
                    e.Email.Contains(searchTerm));
            }

            // 3. Department filter
            if (parameters.DepartmentId.HasValue)
            {
                query = query.Where(e =>
                    e.DepartmentId == parameters.DepartmentId.Value);
            }

            // 4. Designation filter
            if (parameters.DesignationId.HasValue)
            {
                query = query.Where(e =>
                    e.DesignationId == parameters.DesignationId.Value);
            }

            // 5. Active status filter
            if (parameters.IsActive.HasValue)
            {
                query = query.Where(e =>
                    e.IsActive == parameters.IsActive.Value);
            }

            // 6. Count matching records BEFORE pagination
            int totalRecords = await query.CountAsync();

            // 7. Sorting
            string sortBy = parameters.SortBy?.ToLowerInvariant() ?? "employeeid";
            string sortOrder = parameters.SortOrder?.ToLowerInvariant() ?? "asc";

            query = sortBy switch
            {
                "firstname" => sortOrder == "desc"
                    ? query.OrderByDescending(e => e.FirstName).ThenBy(e => e.EmployeeId)
                    : query.OrderBy(e => e.FirstName).ThenBy(e => e.EmployeeId),

                "lastname" => sortOrder == "desc"
                    ? query.OrderByDescending(e => e.LastName).ThenBy(e => e.EmployeeId)
                    : query.OrderBy(e => e.LastName).ThenBy(e => e.EmployeeId),

                "email" => sortOrder == "desc"
                    ? query.OrderByDescending(e => e.Email).ThenBy(e => e.EmployeeId)
                    : query.OrderBy(e => e.Email).ThenBy(e => e.EmployeeId),

                "salary" => sortOrder == "desc"
                    ? query.OrderByDescending(e => e.Salary).ThenBy(e => e.EmployeeId)
                    : query.OrderBy(e => e.Salary).ThenBy(e => e.EmployeeId),

                "joiningdate" => sortOrder == "desc"
                    ? query.OrderByDescending(e => e.JoiningDate).ThenBy(e => e.EmployeeId)
                    : query.OrderBy(e => e.JoiningDate).ThenBy(e => e.EmployeeId),

                _ => sortOrder == "desc"
                    ? query.OrderByDescending(e => e.EmployeeId)
                    : query.OrderBy(e => e.EmployeeId)
            };

            // 8. Pagination
            int pageNumber = Math.Max(1, parameters.PageNumber);
            int pageSize = Math.Clamp(parameters.PageSize, 1, 100);

            var employees = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    FullName = e.FirstName + " " + e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    DateOfBirth = e.DateOfBirth,
                    Gender = e.Gender,
                    Address = e.Address,
                    City = e.City,
                    State = e.State,
                    EmergencyContactNumber = e.EmergencyContactNumber,
                    ProfilePhotoPath = e.ProfilePhotoPath,
                    JoiningDate = e.JoiningDate,
                    Salary = e.Salary,
                    IsActive = e.IsActive,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.DepartmentName,
                    DesignationId = e.DesignationId,
                    DesignationName = e.Designation.DesignationName
                })
                .ToListAsync();

            // 9. Return paginated response
            return new PagedResponseDto<EmployeeResponseDto>
            {
                Data = employees,
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(
                    (double)totalRecords / pageSize)
            };
        }

        public async Task<byte[]> ExportEmployeesToExcelAsync()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .ToListAsync();

            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Employees");

            // Add column headers
            worksheet.Cell(1, 1).Value = "Employee ID";
            worksheet.Cell(1, 2).Value = "First Name";
            worksheet.Cell(1, 3).Value = "Last Name";
            worksheet.Cell(1, 4).Value = "Email";
            worksheet.Cell(1, 5).Value = "Phone";
            worksheet.Cell(1, 6).Value = "Joining Date";
            worksheet.Cell(1, 7).Value = "Salary";
            worksheet.Cell(1, 8).Value = "Department";
            worksheet.Cell(1, 9).Value = "Designation";
            worksheet.Cell(1, 10).Value = "Status";

            // Style headers
            var header = worksheet.Range(1, 1, 1, 10);
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.LightBlue;

            // Add employee data
            for (int i = 0; i < employees.Count; i++)
            {
                var employee = employees[i];
                int row = i + 2;

                worksheet.Cell(row, 1).Value = employee.EmployeeId;
                worksheet.Cell(row, 2).Value = employee.FirstName;
                worksheet.Cell(row, 3).Value = employee.LastName;
                worksheet.Cell(row, 4).Value = employee.Email;
                worksheet.Cell(row, 5).Value = employee.Phone;
                worksheet.Cell(row, 6).Value = employee.JoiningDate.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 7).Value = employee.Salary;
                worksheet.Cell(row, 8).Value = employee.Department?.DepartmentName ?? "";
                worksheet.Cell(row, 9).Value = employee.Designation?.DesignationName ?? "";
                worksheet.Cell(row, 10).Value = employee.IsActive ? "Active" : "Inactive";
            }

            worksheet.Columns().AdjustToContents();

            // Convert workbook to byte array
            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }

        public async Task<byte[]> ExportEmployeesToPdfAsync()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .ToListAsync();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);

                    page.Header()
                        .Text("Employee Management Report")
                        .Bold()
                        .FontSize(20)
                        .FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingTop(20)
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(35);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("ID").Bold();
                                header.Cell().Text("Name").Bold();
                                header.Cell().Text("Email").Bold();
                                header.Cell().Text("Department").Bold();
                                header.Cell().Text("Salary").Bold();
                                header.Cell().Text("Status").Bold();
                            });

                            foreach (var employee in employees)
                            {
                                table.Cell().Text(employee.EmployeeId.ToString());

                                table.Cell().Text(
                                    $"{employee.FirstName} {employee.LastName}");

                                table.Cell().Text(employee.Email);

                                table.Cell().Text(
                                    employee.Department?.DepartmentName ?? "-");

                                table.Cell().Text(employee.Salary.ToString("N2"));

                                table.Cell().Text(
                                    employee.IsActive ? "Active" : "Inactive");
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Generated on: ");
                            text.Span(DateTime.Now.ToString("dd-MM-yyyy HH:mm"));
                        });
                });
            });

            return document.GeneratePdf();
        }
    }
}
