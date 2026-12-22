
using EmployeeManagement.API;
using EmployeeManagement.API.Data;
using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using NUnit.Framework;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;

namespace EmployeeManagement.Tests
{
    [TestFixture]
    public class IntegrationTesting
   {
        // -----------------------------------------
        // JWT AND CLIENT HELPERS
        // -----------------------------------------

        private static HttpClient CreateClient(
            CustomWebApplicationFactory factory,
            string role,
            int? employeeId = null)
        {
            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, "Integration Test User"),
                new Claim(ClaimTypes.Email, "integration@test.com"),
                new Claim(ClaimTypes.Role, role)
            };

            if (employeeId.HasValue)
            {
                claims.Add(new Claim(
                    "EmployeeId",
                    employeeId.Value.ToString()));
            }

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials);

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            var client = factory.CreateClient();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", tokenString);

            return client;
        }

        private static async Task<int> SeedEmployeeAsync(
            CustomWebApplicationFactory factory)
        {
            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var department = new Department
            {
                DepartmentName = "IT",
                Description = "IT Department"
            };

            var designation = new Designation
            {
                DesignationName = "Developer"
            };

            context.Departments.Add(department);
            context.Designations.Add(designation);

            await context.SaveChangesAsync();

            var employee = new Employee
            {
                FirstName = "Test",
                LastName = "Employee",
                Email = "test.employee@example.com",
                Phone = "9876543210",
                JoiningDate = DateTime.UtcNow.Date,
                Salary = 35000,
                IsActive = true,
                DepartmentId = department.DepartmentId,
                DesignationId = designation.DesignationId
            };

            context.Employees.Add(employee);

            await context.SaveChangesAsync();

            return employee.EmployeeId;
        }

        private static async Task<int> SeedLeaveRequestAsync(
            CustomWebApplicationFactory factory,
            int employeeId,
            string status = "Pending")
        {
            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var leave = new LeaveRequest
            {
                EmployeeId = employeeId,
                StartDate = new DateOnly(2027, 1, 10),
                EndDate = new DateOnly(2027, 1, 12),
                Reason = "Personal work",
                Status = status,
                CreatedAtUtc = DateTime.UtcNow
            };

            context.LeaveRequests.Add(leave);

            await context.SaveChangesAsync();

            return leave.LeaveRequestId;
        }

        private static async Task<int> SeedDepartmentAsync(
            CustomWebApplicationFactory factory)
        {
            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var department = new Department
            {
                DepartmentName = "Finance",
                Description = "Finance Department"
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            return department.DepartmentId;
        }

        private static async Task<int> SeedDesignationAsync(
            CustomWebApplicationFactory factory)
        {
            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var designation = new Designation
            {
                DesignationName = "Tester"
            };

            context.Designations.Add(designation);
            await context.SaveChangesAsync();

            return designation.DesignationId;
        }

        // -----------------------------------------
        // DEPARTMENT API TESTS
        // -----------------------------------------

        [Test]
        public async Task GetAllDepartments_ReturnsOk_WhenValidTokenProvided()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync("/api/Department");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetDepartmentById_ReturnsOk_WhenDepartmentExists()
        {
            using var factory = new CustomWebApplicationFactory();

            var id = await SeedDepartmentAsync(factory);
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync($"/api/Department/{id}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetDepartmentById_ReturnsNotFound_WhenDepartmentDoesNotExist()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync("/api/Department/999");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task CreateDepartment_ReturnsCreated_WhenAdminRoleProvided()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var dto = new
            {
                departmentName = "Finance",
                description = "Finance Department"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Department", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        }

        [Test]
        public async Task CreateDepartment_ReturnsForbidden_WhenUserRoleProvided()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var dto = new
            {
                departmentName = "Finance",
                description = "Finance Department"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Department", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        }

        [Test]
        public async Task UpdateDepartment_ReturnsOk_WhenAdminUpdatesDepartment()
        {
            using var factory = new CustomWebApplicationFactory();

            var id = await SeedDepartmentAsync(factory);
            using var client = CreateClient(factory, "Admin");

            var dto = new
            {
                departmentName = "Updated Finance",
                description = "Updated description"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Department/{id}", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task DeleteDepartment_ReturnsOk_WhenNoEmployeesAssigned()
        {
            using var factory = new CustomWebApplicationFactory();

            var id = await SeedDepartmentAsync(factory);
            using var client = CreateClient(factory, "Admin");

            var response = await client.DeleteAsync(
                $"/api/Department/{id}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task DeleteDepartment_ReturnsConflict_WhenEmployeesAssigned()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);

            using var scope = factory.Services.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var employee = await context.Employees
                .FirstAsync(e => e.EmployeeId == employeeId);

            var departmentId = employee.DepartmentId;

            using var client = CreateClient(factory, "Admin");

            var response = await client.DeleteAsync(
                $"/api/Department/{departmentId}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task GetDepartments_ReturnsUnauthorized_WhenNoTokenProvided()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync("/api/Department");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        // -----------------------------------------
        // DESIGNATION API TESTS
        // -----------------------------------------

        [Test]
        public async Task GetAllDesignations_ReturnsOk_WhenValidTokenProvided()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync("/api/Designation");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetDesignationById_ReturnsOk_WhenDesignationExists()
        {
            using var factory = new CustomWebApplicationFactory();

            var id = await SeedDesignationAsync(factory);
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync($"/api/Designation/{id}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetDesignationById_ReturnsNotFound_WhenDesignationDoesNotExist()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync("/api/Designation/999");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task CreateDesignation_ReturnsCreated_WhenAdminRoleProvided()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var dto = new
            {
                designationName = "Senior Developer"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Designation", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        }

        [Test]
        public async Task CreateDesignation_ReturnsForbidden_WhenUserRoleProvided()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var dto = new
            {
                designationName = "Senior Developer"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Designation", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        }

        [Test]
        public async Task CreateDesignation_ReturnsConflict_WhenDuplicateExists()
        {
            using var factory = new CustomWebApplicationFactory();

            var id = await SeedDesignationAsync(factory);
            using var client = CreateClient(factory, "Admin");

            var dto = new
            {
                designationName = " tester "
            };

            var response = await client.PostAsJsonAsync(
                "/api/Designation", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task UpdateDesignation_ReturnsOk_WhenAdminUpdatesDesignation()
        {
            using var factory = new CustomWebApplicationFactory();

            var id = await SeedDesignationAsync(factory);
            using var client = CreateClient(factory, "Admin");

            var dto = new
            {
                designationName = "Senior Tester"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Designation/{id}", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task DeleteDesignation_ReturnsOk_WhenNoEmployeesAssigned()
        {
            using var factory = new CustomWebApplicationFactory();

            var id = await SeedDesignationAsync(factory);
            using var client = CreateClient(factory, "Admin");

            var response = await client.DeleteAsync(
                $"/api/Designation/{id}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task DeleteDesignation_ReturnsConflict_WhenEmployeesAssigned()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);

            using var scope = factory.Services.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var employee = await context.Employees
                .FirstAsync(e => e.EmployeeId == employeeId);

            var designationId = employee.DesignationId;

            using var client = CreateClient(factory, "Admin");

            var response = await client.DeleteAsync(
                $"/api/Designation/{designationId}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        // -----------------------------------------
        // ATTENDANCE API TESTS
        // -----------------------------------------

        [Test]
        public async Task CheckIn_ReturnsOk_WhenEmployeeChecksIn()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employeeId);

            var response = await client.PostAsync(
                "/api/Attendance/check-in", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task CheckIn_ReturnsConflict_WhenEmployeeAlreadyCheckedIn()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employeeId);

            await client.PostAsync("/api/Attendance/check-in", null);

            var response = await client.PostAsync(
                "/api/Attendance/check-in", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task CheckOut_ReturnsOk_WhenEmployeeHasCheckedIn()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employeeId);

            await client.PostAsync("/api/Attendance/check-in", null);

            var response = await client.PostAsync(
                "/api/Attendance/check-out", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task CheckOut_ReturnsConflict_WhenEmployeeHasNotCheckedIn()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employeeId);

            var response = await client.PostAsync(
                "/api/Attendance/check-out", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task CheckOut_ReturnsConflict_WhenEmployeeAlreadyCheckedOut()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employeeId);

            await client.PostAsync("/api/Attendance/check-in", null);
            await client.PostAsync("/api/Attendance/check-out", null);

            var response = await client.PostAsync(
                "/api/Attendance/check-out", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task GetMyAttendance_ReturnsOk_WhenEmployeeIsLinked()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employeeId);

            var response = await client.GetAsync("/api/Attendance/my");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task CheckIn_ReturnsBadRequest_WhenEmployeeIdClaimIsMissing()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.PostAsync(
                "/api/Attendance/check-in", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GetMyAttendance_ReturnsUnauthorized_WhenNoTokenProvided()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync("/api/Attendance/my");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        // -----------------------------------------
        // LEAVE API TESTS
        // -----------------------------------------

        [Test]
        public async Task CreateLeaveRequest_ReturnsCreated_WhenValidRequestProvided()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employeeId);

            var dto = new
            {
                startDate = new DateOnly(2027, 2, 10),
                endDate = new DateOnly(2027, 2, 12),
                reason = "Personal work"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Leave", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        }

        [Test]
        public async Task CreateLeaveRequest_ReturnsBadRequest_WhenEndDateIsEarlier()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employeeId);

            var dto = new
            {
                startDate = new DateOnly(2027, 2, 12),
                endDate = new DateOnly(2027, 2, 10),
                reason = "Personal work"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Leave", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task CreateLeaveRequest_ReturnsConflict_WhenDatesOverlap()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            await SeedLeaveRequestAsync(factory, employeeId);

            using var client = CreateClient(factory, "User", employeeId);

            var dto = new
            {
                startDate = new DateOnly(2027, 1, 11),
                endDate = new DateOnly(2027, 1, 13),
                reason = "Another personal task"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Leave", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task CreateLeaveRequest_ReturnsBadRequest_WhenEmployeeIdMissing()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var dto = new
            {
                startDate = new DateOnly(2027, 2, 10),
                endDate = new DateOnly(2027, 2, 12),
                reason = "Personal work"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Leave", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GetMyLeaveRequests_ReturnsOk_WhenEmployeeIsLinked()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employeeId);

            var response = await client.GetAsync("/api/Leave/my");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task UpdateLeaveStatus_ReturnsOk_WhenAdminApprovesRequest()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            var leaveId = await SeedLeaveRequestAsync(factory, employeeId);

            using var client = CreateClient(factory, "Admin");

            var dto = new
            {
                status = "Approved",
                adminComments = "Approved by manager"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Leave/{leaveId}/status", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task UpdateLeaveStatus_ReturnsOk_WhenAdminRejectsRequest()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);
            var leaveId = await SeedLeaveRequestAsync(factory, employeeId);

            using var client = CreateClient(factory, "Admin");

            var dto = new
            {
                status = "Rejected",
                adminComments = "Insufficient leave balance"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Leave/{leaveId}/status", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task UpdateLeaveStatus_ReturnsNotFound_WhenRequestDoesNotExist()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var dto = new
            {
                status = "Approved",
                adminComments = "Approved"
            };

            var response = await client.PutAsJsonAsync(
                "/api/Leave/999/status", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task UpdateLeaveStatus_ReturnsConflict_WhenRequestAlreadyProcessed()
        {
            using var factory = new CustomWebApplicationFactory();

            var employeeId = await SeedEmployeeAsync(factory);

            var leaveId = await SeedLeaveRequestAsync(
                factory, employeeId, "Approved");

            using var client = CreateClient(factory, "Admin");

            var dto = new
            {
                status = "Rejected",
                adminComments = "Changed decision"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Leave/{leaveId}/status", dto);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task GetMyLeaveRequests_ReturnsUnauthorized_WhenNoTokenProvided()
        {
            using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync("/api/Leave/my");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }
    }
}
