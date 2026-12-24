using EmployeeManagement.API.Data;
using EmployeeManagement.API.Models;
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
    public class EmployeeApiTests
    {
        [Test]
        public async Task GetEmployees_ReturnsUnauthorized_WhenNoTokenProvided()
        {
            //Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();
            // Act
            var response = await client.GetAsync("/api/employee");
            // Assert
            Assert.That(response.StatusCode,Is.EqualTo(System.Net.HttpStatusCode.Unauthorized));
        }
        [Test]
        public async Task GetEmployees_ReturnsOk_WhenValidTokenProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var issuer = configuration["Jwt:Issuer"]!;
            var audience = configuration["Jwt:Audience"]!;
            var key = configuration["Jwt:Key"]!;

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "Test Admin"),
                new Claim(ClaimTypes.Email, "admin@test.com"),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync("/api/Employee");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.OK));
        }
        [Test]
        public async Task CreateEmployee_ReturnsForbidden_WhenUserRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Role, "User")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.PostAsync(
                "/api/Employee",
                new StringContent(
                    "{}",
                    Encoding.UTF8,
                    "application/json"));

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Forbidden));
        }

        [Test]
        public async Task CreateEmployee_ReturnsCreated_WhenAdminRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            // Seed Department and Designation
            using (var scope = factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                context.Departments.Add(new Department
                {
                    DepartmentId = 1,
                    DepartmentName = "IT"
                });

                context.Designations.Add(new Designation
                {
                    DesignationId = 1,
                    DesignationName = "Developer"
                });

                await context.SaveChangesAsync();
            }

            // Generate Admin JWT
            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test Admin"),
            new Claim(ClaimTypes.Role, "Admin")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            var employee = new
            {
                FirstName = "Test",
                LastName = "Employee",
                Email = "test.employee@example.com",
                Phone = "9876543210",
                JoiningDate = DateTime.UtcNow.Date,
                Salary = 35000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1,
                Gender = "Male",
                City = "Hyderabad"
            };

            // Act
            var response = await client.PostAsJsonAsync(
                "/api/Employee", employee);

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Created));
        }

        [Test]
        public async Task GetEmployees_ReturnsUnauthorized_WhenInvalidTokenProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", "invalid.jwt.token");

            // Act
            var response = await client.GetAsync("/api/Employee");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Unauthorized));
        }
        [Test]
        public async Task GetEmployees_ReturnsUnauthorized_WhenExpiredTokenProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Role, "User")
                },
                expires: DateTime.UtcNow.AddMinutes(-10),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync("/api/Employee");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Unauthorized));
        }
        [Test]
        public async Task ExportEmployeesToExcel_ReturnsForbidden_WhenUserRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Role, "User")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync(
                "/api/Employee/export/excel");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Forbidden));
        }
        [Test]
        public async Task ExportEmployeesToPdf_ReturnsForbidden_WhenUserRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Role, "User")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync(
                "/api/Employee/export/pdf");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Forbidden));
        }
        [Test]
        public async Task ExportEmployeesToPdf_ReturnsPdfFile_WhenAdminRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test Admin"),
            new Claim(ClaimTypes.Role, "Admin")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync(
                "/api/Employee/export/pdf");

            var fileContent = await response.Content.ReadAsByteArrayAsync();

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.OK));

            Assert.That(response.Content.Headers.ContentType?.MediaType,
                Is.EqualTo("application/pdf"));

            Assert.That(fileContent.Length, Is.GreaterThan(0));

            Assert.That(Encoding.ASCII.GetString(fileContent.Take(5).ToArray()),
                Is.EqualTo("%PDF-"));
        }
        [Test]
        public async Task ExportEmployeesToExcel_ReturnsExcelFile_WhenAdminRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test Admin"),
            new Claim(ClaimTypes.Role, "Admin")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync(
                "/api/Employee/export/excel");

            var fileContent = await response.Content.ReadAsByteArrayAsync();

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.OK));

            Assert.That(response.Content.Headers.ContentType?.MediaType,
                Is.EqualTo("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"));

            Assert.That(fileContent.Length, Is.GreaterThan(0));
        }
        [Test]
        public async Task GetEmployeeHistory_ReturnsForbidden_WhenUserRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Role, "User")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync(
                "/api/Employee/1/history");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Forbidden));
        }
        [Test]
        public async Task GetAllAttendance_ReturnsForbidden_WhenUserRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Role, "User")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync(
                "/api/Attendance?date=2026-12-21");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Forbidden));
        }
        [Test]
        public async Task GetAllLeaveRequests_ReturnsForbidden_WhenUserRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Role, "User")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync("/api/Leave");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Forbidden));
        }
        [Test]
        public async Task GetAllLeaveRequests_ReturnsOk_WhenAdminRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test Admin"),
            new Claim(ClaimTypes.Role, "Admin")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync("/api/Leave");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.OK));
        }
        [Test]
        public async Task GetAllAttendance_ReturnsOk_WhenAdminRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test Admin"),
            new Claim(ClaimTypes.Role, "Admin")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync(
                "/api/Attendance?date=2026-12-21");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.OK));
        }
        [Test]
        public async Task GetEmployeeHistory_ReturnsOk_WhenAdminRoleProvided()
        {
            // Arrange
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var configuration =
                factory.Services.GetRequiredService<IConfiguration>();

            // Seed employee
            using (var scope = factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                var department = new Department
                {
                    DepartmentName = "IT"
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
                    Email = "history.test@example.com",
                    Phone = "9876543210",
                    JoiningDate = DateTime.UtcNow.Date,
                    Salary = 35000,
                    IsActive = true,
                    DepartmentId = department.DepartmentId,
                    DesignationId = designation.DesignationId
                };

                context.Employees.Add(employee);

                await context.SaveChangesAsync();
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: new[]
                {
            new Claim(ClaimTypes.Name, "Test Admin"),
            new Claim(ClaimTypes.Role, "Admin")
                },
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", tokenString);

            // Act
            var response = await client.GetAsync("/api/Employee/1/history");

            // Assert
            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.OK));
        }

        // ----------------------------------------------------
        // DEPARTMENT API TESTS
        // ----------------------------------------------------

        [Test]
        public async Task GetAllDepartments_ReturnsOk()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync("/api/Department");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetDepartmentById_ReturnsOk_WhenDepartmentExists()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var id = await SeedDepartmentAsync(factory);

            var response = await client.GetAsync($"/api/Department/{id}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetDepartmentById_ReturnsNotFound_WhenDepartmentDoesNotExist()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync("/api/Department/9999");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task CreateDepartment_ReturnsCreated_WhenAdmin()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var department = new
            {
                DepartmentName = "Human Resources",
                Description = "HR Department"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Department", department);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        }

        [Test]
        public async Task CreateDepartment_ReturnsForbidden_WhenUser()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var department = new
            {
                DepartmentName = "Finance",
                Description = "Finance Department"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Department", department);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        }

        [Test]
        public async Task UpdateDepartment_ReturnsOk_WhenDepartmentExists()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var id = await SeedDepartmentAsync(factory);

            var updatedDepartment = new
            {
                DepartmentName = "Updated IT",
                Description = "Updated description"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Department/{id}", updatedDepartment);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task DeleteDepartment_ReturnsOk_WhenNoEmployeesAssigned()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var id = await SeedDepartmentAsync(factory);

            var response = await client.DeleteAsync(
                $"/api/Department/{id}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task DeleteDepartment_ReturnsConflict_WhenEmployeesAreAssigned()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var employee = await SeedEmployeeAsync(factory);

            var response = await client.DeleteAsync(
                $"/api/Department/{employee.DepartmentId}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        // ----------------------------------------------------
        // DESIGNATION API TESTS
        // ----------------------------------------------------

        [Test]
        public async Task GetAllDesignations_ReturnsOk()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync("/api/Designation");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetDesignationById_ReturnsOk_WhenDesignationExists()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var id = await SeedDesignationAsync(factory);

            var response = await client.GetAsync($"/api/Designation/{id}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetDesignationById_ReturnsNotFound_WhenDesignationDoesNotExist()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync("/api/Designation/9999");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task CreateDesignation_ReturnsCreated_WhenAdmin()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var designation = new
            {
                DesignationName = "Senior Developer"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Designation", designation);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        }

        [Test]
        public async Task CreateDesignation_ReturnsForbidden_WhenUser()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var designation = new
            {
                DesignationName = "Tester"
            };

            var response = await client.PostAsJsonAsync(
                "/api/Designation", designation);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        }

        [Test]
        public async Task CreateDesignation_ReturnsConflict_WhenDuplicateExists()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            await SeedDesignationAsync(factory, "Developer");

            var designation = new
            {
                DesignationName = " developer "
            };

            var response = await client.PostAsJsonAsync(
                "/api/Designation", designation);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task UpdateDesignation_ReturnsOk_WhenDesignationExists()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var id = await SeedDesignationAsync(factory);

            var updatedDesignation = new
            {
                DesignationName = "Lead Developer"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Designation/{id}", updatedDesignation);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task UpdateDesignation_ReturnsConflict_WhenNewNameAlreadyExists()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var firstId = await SeedDesignationAsync(factory, "Developer");
            await SeedDesignationAsync(factory, "Tester");

            var updatedDesignation = new
            {
                DesignationName = "Tester"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Designation/{firstId}", updatedDesignation);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task DeleteDesignation_ReturnsOk_WhenNoEmployeesAssigned()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var id = await SeedDesignationAsync(factory);

            var response = await client.DeleteAsync(
                $"/api/Designation/{id}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task DeleteDesignation_ReturnsConflict_WhenEmployeesAreAssigned()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var employee = await SeedEmployeeAsync(factory);

            var response = await client.DeleteAsync(
                $"/api/Designation/{employee.DesignationId}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        // ----------------------------------------------------
        // ATTENDANCE API TESTS
        // ----------------------------------------------------

        [Test]
        public async Task CheckIn_ReturnsOk_WhenEmployeeChecksIn()
        {
            await using var factory = new CustomWebApplicationFactory();

            var employee = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employee.EmployeeId);

            var response = await client.PostAsync(
                "/api/Attendance/check-in", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task CheckIn_ReturnsConflict_WhenEmployeeAlreadyCheckedIn()
        {
            await using var factory = new CustomWebApplicationFactory();

            var employee = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employee.EmployeeId);

            await client.PostAsync("/api/Attendance/check-in", null);

            var response = await client.PostAsync(
                "/api/Attendance/check-in", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task CheckOut_ReturnsConflict_WhenEmployeeHasNotCheckedIn()
        {
            await using var factory = new CustomWebApplicationFactory();

            var employee = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employee.EmployeeId);

            var response = await client.PostAsync(
                "/api/Attendance/check-out", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task CheckOut_ReturnsOk_AfterSuccessfulCheckIn()
        {
            await using var factory = new CustomWebApplicationFactory();

            var employee = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employee.EmployeeId);

            await client.PostAsync("/api/Attendance/check-in", null);

            var response = await client.PostAsync(
                "/api/Attendance/check-out", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task CheckOut_ReturnsConflict_WhenEmployeeAlreadyCheckedOut()
        {
            await using var factory = new CustomWebApplicationFactory();

            var employee = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employee.EmployeeId);

            await client.PostAsync("/api/Attendance/check-in", null);
            await client.PostAsync("/api/Attendance/check-out", null);

            var response = await client.PostAsync(
                "/api/Attendance/check-out", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task GetMyAttendance_ReturnsOk_WhenEmployeeIsLinked()
        {
            await using var factory = new CustomWebApplicationFactory();

            var employee = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employee.EmployeeId);

            var response = await client.GetAsync("/api/Attendance/my");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task CheckIn_ReturnsBadRequest_WhenEmployeeIdClaimIsMissing()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.PostAsync(
                "/api/Attendance/check-in", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GetMyAttendance_ReturnsUnauthorized_WhenNoTokenProvided()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync("/api/Attendance/my");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        // ----------------------------------------------------
        // LEAVE API TESTS
        // ----------------------------------------------------

        [Test]
        public async Task CreateLeaveRequest_ReturnsCreated_WhenRequestIsValid()
        {
            await using var factory = new CustomWebApplicationFactory();

            var employee = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employee.EmployeeId);

            var startDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2));
            var leave = new
            {
                StartDate = startDate,
                EndDate = startDate.AddDays(2),
                Reason = "Personal work"
            };

            var response = await client.PostAsJsonAsync("/api/Leave", leave);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        }

        [Test]
        public async Task CreateLeaveRequest_ReturnsBadRequest_WhenEndDateIsEarlier()
        {
            await using var factory = new CustomWebApplicationFactory();

            var employee = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employee.EmployeeId);

            var startDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5));
            var leave = new
            {
                StartDate = startDate,
                EndDate = startDate.AddDays(-2),
                Reason = "Personal work"
            };

            var response = await client.PostAsJsonAsync("/api/Leave", leave);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task CreateLeaveRequest_ReturnsBadRequest_WhenReasonIsEmpty()
        {
            await using var factory = new CustomWebApplicationFactory();

            var employee = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employee.EmployeeId);

            var startDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2));
            var leave = new
            {
                StartDate = startDate,
                EndDate = startDate.AddDays(1),
                Reason = " "
            };

            var response = await client.PostAsJsonAsync("/api/Leave", leave);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task CreateLeaveRequest_ReturnsNotFound_WhenEmployeeDoesNotExist()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User", 9999);

            var startDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2));
            var leave = new
            {
                StartDate = startDate,
                EndDate = startDate.AddDays(1),
                Reason = "Personal work"
            };

            var response = await client.PostAsJsonAsync("/api/Leave", leave);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task CreateLeaveRequest_ReturnsConflict_WhenDatesOverlapPendingRequest()
        {
            await using var factory = new CustomWebApplicationFactory();

            var seeded = await SeedLeaveRequestAsync(factory, "Pending");
            using var client = CreateClient(factory, "User", seeded.EmployeeId);

            var leave = new
            {
                StartDate = seeded.StartDate.AddDays(1),
                EndDate = seeded.StartDate.AddDays(3),
                Reason = "Overlapping leave"
            };

            var response = await client.PostAsJsonAsync("/api/Leave", leave);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task GetMyLeaveRequests_ReturnsOk_WhenEmployeeIsLinked()
        {
            await using var factory = new CustomWebApplicationFactory();

            var employee = await SeedEmployeeAsync(factory);
            using var client = CreateClient(factory, "User", employee.EmployeeId);

            var response = await client.GetAsync("/api/Leave/my");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GetMyLeaveRequests_ReturnsBadRequest_WhenEmployeeIdClaimIsMissing()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "User");

            var response = await client.GetAsync("/api/Leave/my");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task UpdateLeaveStatus_ReturnsOk_WhenAdminApprovesPendingRequest()
        {
            await using var factory = new CustomWebApplicationFactory();

            var seeded = await SeedLeaveRequestAsync(factory, "Pending");
            using var client = CreateClient(factory, "Admin");

            var update = new
            {
                Status = "Approved",
                AdminComments = "Approved"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Leave/{seeded.LeaveRequestId}/status", update);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task UpdateLeaveStatus_ReturnsOk_WhenAdminRejectsPendingRequest()
        {
            await using var factory = new CustomWebApplicationFactory();

            var seeded = await SeedLeaveRequestAsync(factory, "Pending");
            using var client = CreateClient(factory, "Admin");

            var update = new
            {
                Status = "Rejected",
                AdminComments = "Rejected"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Leave/{seeded.LeaveRequestId}/status", update);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task UpdateLeaveStatus_ReturnsNotFound_WhenRequestDoesNotExist()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = CreateClient(factory, "Admin");

            var update = new
            {
                Status = "Approved",
                AdminComments = "Approved"
            };

            var response = await client.PutAsJsonAsync(
                "/api/Leave/9999/status", update);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task UpdateLeaveStatus_ReturnsConflict_WhenRequestIsAlreadyProcessed()
        {
            await using var factory = new CustomWebApplicationFactory();

            var seeded = await SeedLeaveRequestAsync(factory, "Approved");
            using var client = CreateClient(factory, "Admin");

            var update = new
            {
                Status = "Rejected",
                AdminComments = "Trying to change an approved request"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Leave/{seeded.LeaveRequestId}/status", update);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        }

        [Test]
        public async Task UpdateLeaveStatus_ReturnsBadRequest_WhenStatusIsInvalid()
        {
            await using var factory = new CustomWebApplicationFactory();

            var seeded = await SeedLeaveRequestAsync(factory, "Pending");
            using var client = CreateClient(factory, "Admin");

            var update = new
            {
                Status = "Waiting",
                AdminComments = "Invalid status"
            };

            var response = await client.PutAsJsonAsync(
                $"/api/Leave/{seeded.LeaveRequestId}/status", update);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GetMyLeaveRequests_ReturnsUnauthorized_WhenNoTokenProvided()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync("/api/Leave/my");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GlobalExceptionMiddleware_ArgumentException_ReturnsBadRequest()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync(
                "/api/test-exceptions/bad-request");

            var content = await response.Content.ReadAsStringAsync();

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.BadRequest));

            Assert.That(content, Does.Contain("Invalid request"));
        }

        [Test]
        public async Task GlobalExceptionMiddleware_UnexpectedException_ReturnsInternalServerError()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync(
                "/api/test-exceptions/server-error");

            var content = await response.Content.ReadAsStringAsync();

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.InternalServerError));

            Assert.That(content,
                Does.Contain("An unexpected error occurred. Please try again later."));
        }

        [Test]
        public async Task GlobalExceptionMiddleware_KeyNotFoundException_ReturnsNotFound()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync(
                "/api/test-exceptions/not-found");

            var content = await response.Content.ReadAsStringAsync();

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.NotFound));

            Assert.That(content, Does.Contain("Resource not found"));
        }

        [Test]
        public async Task GlobalExceptionMiddleware_UnauthorizedAccessException_ReturnsForbidden()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync(
                "/api/test-exceptions/forbidden");

            var content = await response.Content.ReadAsStringAsync();

            Assert.That(response.StatusCode,
                Is.EqualTo(System.Net.HttpStatusCode.Forbidden));

            Assert.That(content,
                Does.Contain("You are not authorized to perform this action."));
        }

        [Test]
        public async Task HealthCheck_Liveness_ReturnsHealthy()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync("/health/live");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            var content = await response.Content.ReadAsStringAsync();

            Assert.That(content, Does.Contain("Healthy"));
            Assert.That(content, Does.Contain("self"));
        }

        [Test]
        public async Task HealthCheck_Readiness_ReturnsHealthy()
        {
            await using var factory = new CustomWebApplicationFactory();
            using var client = factory.CreateClient();

            var response = await client.GetAsync("/health/ready");

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            var content = await response.Content.ReadAsStringAsync();

            Assert.That(content, Does.Contain("Healthy"));
            Assert.That(content, Does.Contain("database"));
        }
        // ----------------------------------------------------
        // SHARED TEST HELPERS
        // ----------------------------------------------------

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
                claims.Add(new Claim("EmployeeId", employeeId.Value.ToString()));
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

        private static async Task<int> SeedDepartmentAsync(
            CustomWebApplicationFactory factory)
        {
            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var department = new Department
            {
                DepartmentName = "IT"
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            return department.DepartmentId;
        }

        private static async Task<int> SeedDesignationAsync(
            CustomWebApplicationFactory factory,
            string name = "Developer")
        {
            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var designation = new Designation
            {
                DesignationName = name
            };

            context.Designations.Add(designation);
            await context.SaveChangesAsync();

            return designation.DesignationId;
        }

        private static async Task<(
            int EmployeeId,
            int DepartmentId,
            int DesignationId)> SeedEmployeeAsync(
                CustomWebApplicationFactory factory)
        {
            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var department = new Department
            {
                DepartmentName = "IT"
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
                FirstName = "Integration",
                LastName = "Test",
                Email = "integration.employee@example.com",
                Phone = "9876543210",
                JoiningDate = DateTime.UtcNow.Date,
                Salary = 35000,
                IsActive = true,
                DepartmentId = department.DepartmentId,
                DesignationId = designation.DesignationId
            };

            context.Employees.Add(employee);
            await context.SaveChangesAsync();

            return (
                employee.EmployeeId,
                department.DepartmentId,
                designation.DesignationId);
        }

        private static async Task<(
            int EmployeeId,
            int LeaveRequestId,
            DateOnly StartDate)> SeedLeaveRequestAsync(
                CustomWebApplicationFactory factory,
                string status)
        {
            var employee = await SeedEmployeeAsync(factory);

            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var startDate = DateOnly.FromDateTime(
                DateTime.UtcNow.AddDays(5));

            var leaveRequest = new LeaveRequest
            {
                EmployeeId = employee.EmployeeId,
                StartDate = startDate,
                EndDate = startDate.AddDays(2),
                Reason = "Integration test leave",
                Status = status,
                CreatedAtUtc = DateTime.UtcNow
            };

            context.LeaveRequests.Add(leaveRequest);
            await context.SaveChangesAsync();

            return (
                employee.EmployeeId,
                leaveRequest.LeaveRequestId,
                startDate);
        }
    }
}
