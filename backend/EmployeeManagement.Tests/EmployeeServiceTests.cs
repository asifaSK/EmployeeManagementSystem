using ClosedXML.Excel;
using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Services;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace EmployeeManagement.Tests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public async Task UpdateEmployeePhotoAsync_WhenEmployeeExists_ReturnsTrue()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "EmployeeDb")
                .Options;

            await using var context = new ApplicationDbContext(options);
            var employee = new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                DepartmentId = 1,
                DesignationId = 1
            };
            context.Employees.Add(employee);
            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();

            var service = new EmployeeService(context, logger);
            string photoPath = "/uploads/employees/ramya.jpg";


            //Act
            var result = await service.UpdateEmployeePhotoAsync(1, photoPath);

            //Assert
            Assert.That(result, Is.True);
            var updatedEmployee = await context.Employees.FindAsync(1);
            Assert.That(updatedEmployee!.ProfilePhotoPath, Is.EqualTo(photoPath));

        }

        [Test]
        public async Task UpdateEmployeePhotoAsync_WhenEmployeeDoesNotExist_ReturnsFalse()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act
            var result = await service.UpdateEmployeePhotoAsync(
                999, "/uploads/employees/photo.jpg");

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task DeleteEmployeeAsync_WhenEmployeeExists_ReturnsTrue()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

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

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                DepartmentId = 1,
                DesignationId = 1
            });

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act
            var result = await service.DeleteEmployeeAsync(1);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(await context.Employees.AnyAsync(e => e.EmployeeId == 1), Is.False);
        }

        [Test]
        public async Task DeleteEmployeeAsync_WhenEmployeeDoesNotExist_ReturnsFalse()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act
            var result = await service.DeleteEmployeeAsync(999);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetEmployeeByIdAsync_WhenEmployeeExists_ReturnsEmployeeDetails()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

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

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                DepartmentId = 1,
                DesignationId = 1
            });

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act
            var result = await service.GetEmployeeByIdAsync(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.EmployeeId, Is.EqualTo(1));
            Assert.That(result.FullName, Is.EqualTo("Ramya Rao"));
            Assert.That(result.DepartmentName, Is.EqualTo("IT"));
            Assert.That(result.DesignationName, Is.EqualTo("Developer"));
        }

        [Test]
        public async Task GetEmployeeByIdAsync_WhenEmployeeDoesNotExist_ReturnsNull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act
            var result = await service.GetEmployeeByIdAsync(999);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task CreateEmployeeAsync_WhenValidDataProvided_CreatesEmployeeAndHistory()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            // Create sample Department
            context.Departments.Add(new Department
            {
                DepartmentId = 1,
                DepartmentName = "IT"
            });

            // Create sample Designation
            context.Designations.Add(new Designation
            {
                DesignationId = 1,
                DesignationName = "Developer"
            });

            await context.SaveChangesAsync();

            // Prepare employee details
            var dto = new CreateEmployeeDto
            {
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                Phone = "9876543210",
                JoiningDate = new DateTime(2024, 1, 1),
                Salary = 50000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1
            };

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act
            var result = await service.CreateEmployeeAsync(dto, "Admin");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.EmployeeId, Is.GreaterThan(0));
            Assert.That(result.FullName, Is.EqualTo("Ramya Rao"));
            Assert.That(result.Email, Is.EqualTo("ramya@example.com"));

            var savedEmployee = await context.Employees
                .FirstOrDefaultAsync(e => e.Email == "ramya@example.com");

            Assert.That(savedEmployee, Is.Not.Null);

            var history = await context.EmployeeHistories
                .FirstOrDefaultAsync(h => h.EmployeeId == result.EmployeeId);

            Assert.That(history, Is.Not.Null);
            Assert.That(history!.Action, Is.EqualTo("Employee Created"));
            Assert.That(history.ChangedBy, Is.EqualTo("Admin"));
        }

        [Test]
        public async Task CreateEmployeeAsync_WhenEmailAlreadyExists_ThrowsInvalidOperationException()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                DepartmentId = 1,
                DesignationId = 1
            });

            await context.SaveChangesAsync();

            var dto = new CreateEmployeeDto
            {
                FirstName = "Priya",
                LastName = "Reddy",
                Email = "ramya@example.com",
                JoiningDate = DateTime.Today,
                Salary = 40000,
                DepartmentId = 1,
                DesignationId = 1
            };

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act & Assert
            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await service.CreateEmployeeAsync(dto, "Admin"));

            Assert.That(
                exception!.Message,
                Is.EqualTo("An employee with this email already exists."));
        }
        [Test]
        public async Task CreateEmployeeAsync_WhenDepartmentDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            // Add Designation, but no Department
            context.Designations.Add(new Designation
            {
                DesignationId = 1,
                DesignationName = "Developer"
            });

            await context.SaveChangesAsync();

            var dto = new CreateEmployeeDto
            {
                FirstName = "Priya",
                LastName = "Reddy",
                Email = "priya@example.com",
                JoiningDate = DateTime.Today,
                Salary = 40000,
                DepartmentId = 99,
                DesignationId = 1
            };

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act & Assert
            var exception = Assert.ThrowsAsync<ArgumentException>(
                async () => await service.CreateEmployeeAsync(dto, "Admin"));

            Assert.That(exception!.Message, Is.EqualTo("Department not found."));
        }

        [Test]
        public async Task CreateEmployeeAsync_WhenDesignationDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            // Add Department, but no Designation
            context.Departments.Add(new Department
            {
                DepartmentId = 1,
                DepartmentName = "IT"
            });

            await context.SaveChangesAsync();

            var dto = new CreateEmployeeDto
            {
                FirstName = "Priya",
                LastName = "Reddy",
                Email = "priya@example.com",
                JoiningDate = DateTime.Today,
                Salary = 40000,
                DepartmentId = 1,
                DesignationId = 99
            };

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act & Assert
            var exception = Assert.ThrowsAsync<ArgumentException>(
                async () => await service.CreateEmployeeAsync(dto, "Admin"));

            Assert.That(exception!.Message, Is.EqualTo("Designation not found."));
        }

        [Test]
        public async Task UpdateEmployeeAsync_WhenValidDataProvided_UpdatesEmployeeAndRecordsHistory()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.AddRange(
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" }
            );

            context.Designations.AddRange(
                new Designation { DesignationId = 1, DesignationName = "Developer" },
                new Designation { DesignationId = 2, DesignationName = "Manager" }
            );

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                JoiningDate = new DateTime(2024, 1, 1),
                Salary = 50000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1
            });

            await context.SaveChangesAsync();

            var dto = new UpdateEmployeeDto
            {
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                JoiningDate = new DateTime(2024, 1, 1),
                Salary = 60000,
                IsActive = false,
                DepartmentId = 2,
                DesignationId = 2
            };

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act
            var result = await service.UpdateEmployeeAsync(1, dto, "Admin");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Salary, Is.EqualTo(60000));
            Assert.That(result.IsActive, Is.False);
            Assert.That(result.DepartmentName, Is.EqualTo("HR"));
            Assert.That(result.DesignationName, Is.EqualTo("Manager"));

            var history = await context.EmployeeHistories
                .Where(h => h.EmployeeId == 1)
                .ToListAsync();

            Assert.That(history, Has.Count.EqualTo(4));

            Assert.That(history.Any(h => h.Action == "Salary Changed"), Is.True);
            Assert.That(history.Any(h => h.Action == "Department Changed"), Is.True);
            Assert.That(history.Any(h => h.Action == "Designation Changed"), Is.True);
            Assert.That(history.Any(h => h.Action == "Employment Status Changed"), Is.True);

            Assert.That(history.All(h => h.ChangedBy == "Admin"), Is.True);
        }

        [Test]
        public async Task UpdateEmployeeAsync_WhenEmployeeDoesNotExist_ReturnsNull()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            var dto = new UpdateEmployeeDto
            {
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                JoiningDate = DateTime.Today,
                Salary = 50000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1
            };

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            // Act
            var result = await service.UpdateEmployeeAsync(999, dto, "Admin");

            // Assert
            Assert.That(result, Is.Null);
            Assert.That(await context.EmployeeHistories.AnyAsync(), Is.False);
        }

        [Test]
        public async Task UpdateEmployeeAsync_WhenEmailAlreadyExists_ThrowsInvalidOperationException()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    DepartmentId = 1,
                    DesignationId = 1
                }
            );

            await context.SaveChangesAsync();

            var dto = new UpdateEmployeeDto
            {
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "priya@example.com",
                JoiningDate = DateTime.Today,
                Salary = 50000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1
            };

                var logger = new NullLogger<EmployeeService>();
                var service = new EmployeeService(context, logger);

            var exception = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await service.UpdateEmployeeAsync(1, dto, "Admin")
            );

            Assert.That(
                exception!.Message,
                Is.EqualTo("Another employee already uses this email.")
            );
        }

        [Test]
        public async Task UpdateEmployeeAsync_WhenDepartmentDoesNotExist_ThrowsArgumentException()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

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

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                Salary = 50000,
                JoiningDate = DateTime.Today,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1
            });

            await context.SaveChangesAsync();

            var dto = new UpdateEmployeeDto
            {
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                JoiningDate = DateTime.Today,
                Salary = 60000,
                IsActive = true,
                DepartmentId = 999,
                DesignationId = 1
            };

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var exception = Assert.ThrowsAsync<ArgumentException>(
                async () => await service.UpdateEmployeeAsync(1, dto, "Admin"));

            Assert.That(exception!.Message, Is.EqualTo("Department not found."));
        }

        [Test]
        public async Task UpdateEmployeeAsync_WhenDesignationDoesNotExist_ThrowsArgumentException()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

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

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                Salary = 50000,
                JoiningDate = DateTime.Today,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1
            });

            await context.SaveChangesAsync();

            var dto = new UpdateEmployeeDto
            {
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                JoiningDate = DateTime.Today,
                Salary = 60000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 999
            };

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var exception = Assert.ThrowsAsync<ArgumentException>(
                async () => await service.UpdateEmployeeAsync(1, dto, "Admin"));

            Assert.That(exception!.Message, Is.EqualTo("Designation not found."));
        }

        [Test]
        public async Task SearchEmployeesAsync_ByName_ReturnsMatchingEmployees()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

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

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 60000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                SearchTerm = "Ramya"
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Has.Count.EqualTo(1));
            Assert.That(result.Data[0].FirstName, Is.EqualTo("Ramya"));
            Assert.That(result.Data[0].FullName, Is.EqualTo("Ramya Rao"));
            Assert.That(result.TotalRecords, Is.EqualTo(1));
        }

        [Test]
        public async Task SearchEmployeesAsync_ByEmail_ReturnsMatchingEmployees()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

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

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 60000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                SearchTerm = "priya@example.com"
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Has.Count.EqualTo(1));
            Assert.That(result.Data[0].Email, Is.EqualTo("priya@example.com"));
            Assert.That(result.TotalRecords, Is.EqualTo(1));
        }

        [Test]
        public async Task SearchEmployeesAsync_ByDepartment_ReturnsMatchingEmployees()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.AddRange(
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 60000,
                    IsActive = true,
                    DepartmentId = 2,
                    DesignationId = 1
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                DepartmentId = 1
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Has.Count.EqualTo(1));
            Assert.That(result.Data[0].DepartmentId, Is.EqualTo(1));
            Assert.That(result.Data[0].FullName, Is.EqualTo("Ramya Rao"));
            Assert.That(result.TotalRecords, Is.EqualTo(1));
        }

        [Test]
        public async Task SearchEmployeesAsync_ByDesignation_ReturnsMatchingEmployees()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.AddRange(
                new Designation { DesignationId = 1, DesignationName = "Developer" },
                new Designation { DesignationId = 2, DesignationName = "Manager" }
            );

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 60000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 2
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                DesignationId = 2
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Has.Count.EqualTo(1));
            Assert.That(result.Data[0].DesignationId, Is.EqualTo(2));
            Assert.That(result.Data[0].FullName, Is.EqualTo("Priya Sharma"));
            Assert.That(result.TotalRecords, Is.EqualTo(1));
        }

        [Test]
        public async Task SearchEmployeesAsync_ByActiveStatus_ReturnsOnlyActiveEmployees()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 60000,
                    IsActive = false,
                    DepartmentId = 1,
                    DesignationId = 1
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                IsActive = true
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Has.Count.EqualTo(1));
            Assert.That(result.Data[0].IsActive, Is.True);
            Assert.That(result.Data[0].FullName, Is.EqualTo("Ramya Rao"));
            Assert.That(result.TotalRecords, Is.EqualTo(1));
        }

        [Test]
        public async Task SearchEmployeesAsync_SortBySalaryDescending_ReturnsHighestSalaryFirst()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 80000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 3,
                    FirstName = "Anu",
                    LastName = "Kumar",
                    Email = "anu@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 60000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                SortBy = "salary",
                SortOrder = "desc"
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Has.Count.EqualTo(3));
            Assert.That(result.Data[0].Salary, Is.EqualTo(80000));
            Assert.That(result.Data[1].Salary, Is.EqualTo(60000));
            Assert.That(result.Data[2].Salary, Is.EqualTo(50000));
        }

        [Test]
        public async Task SearchEmployeesAsync_WithPagination_ReturnsCorrectPage()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            for (int i = 1; i <= 5; i++)
            {
                context.Employees.Add(new Employee
                {
                    EmployeeId = i,
                    FirstName = $"Employee{i}",
                    LastName = "Test",
                    Email = $"employee{i}@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                });
            }

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                PageNumber = 2,
                PageSize = 2
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Has.Count.EqualTo(2));
            Assert.That(result.Data[0].EmployeeId, Is.EqualTo(3));
            Assert.That(result.Data[1].EmployeeId, Is.EqualTo(4));
            Assert.That(result.TotalRecords, Is.EqualTo(5));
            Assert.That(result.PageNumber, Is.EqualTo(2));
            Assert.That(result.PageSize, Is.EqualTo(2));
            Assert.That(result.TotalPages, Is.EqualTo(3));
        }

        [Test]
        public async Task SearchEmployeesAsync_WithInvalidPageNumber_UsesPageOne()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            for (int i = 1; i <= 3; i++)
            {
                context.Employees.Add(new Employee
                {
                    EmployeeId = i,
                    FirstName = $"Employee{i}",
                    LastName = "Test",
                    Email = $"employee{i}@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                });
            }

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                PageNumber = 0,
                PageSize = 2
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.PageNumber, Is.EqualTo(1));
            Assert.That(result.Data, Has.Count.EqualTo(2));
            Assert.That(result.Data[0].EmployeeId, Is.EqualTo(1));
            Assert.That(result.TotalRecords, Is.EqualTo(3));
        }

        [Test]
        public async Task SearchEmployeesAsync_WhenPageSizeExceeds100_LimitsPageSizeTo100()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            for (int i = 1; i <= 105; i++)
            {
                context.Employees.Add(new Employee
                {
                    EmployeeId = i,
                    FirstName = $"Employee{i}",
                    LastName = "Test",
                    Email = $"employee{i}@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                });
            }

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                PageNumber = 1,
                PageSize = 150
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.PageSize, Is.EqualTo(100));
            Assert.That(result.Data, Has.Count.EqualTo(100));
            Assert.That(result.TotalRecords, Is.EqualTo(105));
            Assert.That(result.TotalPages, Is.EqualTo(2));
        }

        [Test]
        public async Task SearchEmployeesAsync_SortByFirstNameAscending_ReturnsAlphabeticalOrder()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Anu",
                    LastName = "Kumar",
                    Email = "anu@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 60000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 3,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 70000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                SortBy = "firstname",
                SortOrder = "asc"
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Has.Count.EqualTo(3));
            Assert.That(result.Data[0].FirstName, Is.EqualTo("Anu"));
            Assert.That(result.Data[1].FirstName, Is.EqualTo("Priya"));
            Assert.That(result.Data[2].FirstName, Is.EqualTo("Ramya"));
        }

        [Test]
        public async Task SearchEmployeesAsync_WhenNoEmployeesMatch_ReturnsEmptyResult()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                JoiningDate = DateTime.Today,
                Salary = 50000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1
            });

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                SearchTerm = "UnknownEmployee"
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Is.Empty);
            Assert.That(result.TotalRecords, Is.EqualTo(0));
            Assert.That(result.TotalPages, Is.EqualTo(0));
        }

        [Test]
        public async Task SearchEmployeesAsync_WithoutSortParameters_DefaultsToEmployeeIdAscending()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 3,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 70000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Anu",
                    LastName = "Kumar",
                    Email = "anu@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 60000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto();

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Has.Count.EqualTo(3));
            Assert.That(result.Data[0].EmployeeId, Is.EqualTo(1));
            Assert.That(result.Data[1].EmployeeId, Is.EqualTo(2));
            Assert.That(result.Data[2].EmployeeId, Is.EqualTo(3));
        }

        [Test]
        public async Task SearchEmployeesAsync_WithInvalidSortColumn_DefaultsToEmployeeIdAscending()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 60000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var parameters = new EmployeeQueryParametersDto
            {
                SortBy = "invalidcolumn",
                SortOrder = "asc"
            };

            var result = await service.SearchEmployeesAsync(parameters);

            Assert.That(result.Data, Has.Count.EqualTo(2));
            Assert.That(result.Data[0].EmployeeId, Is.EqualTo(1));
            Assert.That(result.Data[1].EmployeeId, Is.EqualTo(2));
        }

        [Test]
        public async Task GetAllEmployeesAsync_ReturnsAllEmployeesWithDetails()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.AddRange(
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" }
            );

            context.Designations.AddRange(
                new Designation { DesignationId = 1, DesignationName = "Developer" },
                new Designation { DesignationId = 2, DesignationName = "Manager" }
            );

            context.Employees.AddRange(
                new Employee
                {
                    EmployeeId = 1,
                    FirstName = "Ramya",
                    LastName = "Rao",
                    Email = "ramya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 50000,
                    IsActive = true,
                    DepartmentId = 1,
                    DesignationId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                    FirstName = "Priya",
                    LastName = "Sharma",
                    Email = "priya@example.com",
                    JoiningDate = DateTime.Today,
                    Salary = 60000,
                    IsActive = true,
                    DepartmentId = 2,
                    DesignationId = 2
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var result = await service.GetAllEmployeesAsync();

            Assert.That(result, Has.Count.EqualTo(2));

            Assert.That(result[0].FullName, Is.EqualTo("Ramya Rao"));
            Assert.That(result[0].DepartmentName, Is.EqualTo("IT"));
            Assert.That(result[0].DesignationName, Is.EqualTo("Developer"));

            Assert.That(result[1].FullName, Is.EqualTo("Priya Sharma"));
            Assert.That(result[1].DepartmentName, Is.EqualTo("HR"));
            Assert.That(result[1].DesignationName, Is.EqualTo("Manager"));
        }

        [Test]
        public async Task GetAllEmployeesAsync_WhenNoEmployeesExist_ReturnsEmptyList()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var result = await service.GetAllEmployeesAsync();

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetAllEmployeesAsync_ReturnsEmployeeProfileDetails()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                JoiningDate = DateTime.Today,
                Salary = 50000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1,
                DateOfBirth = new DateTime(1998, 5, 10),
                Gender = "Female",
                Address = "Main Road",
                City = "Hyderabad",
                State = "Telangana",
                EmergencyContactNumber = "9876543210",
                ProfilePhotoPath = "/uploads/employees/ramya.jpg"
            });

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var result = await service.GetAllEmployeesAsync();

            Assert.That(result, Has.Count.EqualTo(1));

            Assert.That(result[0].DateOfBirth, Is.EqualTo(new DateTime(1998, 5, 10)));
            Assert.That(result[0].Gender, Is.EqualTo("Female"));
            Assert.That(result[0].Address, Is.EqualTo("Main Road"));
            Assert.That(result[0].City, Is.EqualTo("Hyderabad"));
            Assert.That(result[0].State, Is.EqualTo("Telangana"));
            Assert.That(result[0].EmergencyContactNumber, Is.EqualTo("9876543210"));
            Assert.That(result[0].ProfilePhotoPath, Is.EqualTo("/uploads/employees/ramya.jpg"));
        }

        [Test]
        public async Task GetEmployeeHistoryAsync_WhenHistoryExists_ReturnsHistoryRecords()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department { DepartmentId = 1, DepartmentName = "IT" }
            );

            context.Designations.Add(
                new Designation { DesignationId = 1, DesignationName = "Developer" }
            );

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                JoiningDate = DateTime.Today,
                Salary = 50000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1
            });

            context.EmployeeHistories.AddRange(
                new EmployeeHistory
                {
                    HistoryId = 1,
                    EmployeeId = 1,
                    Action = "Employee Created",
                    OldValue = null,
                    NewValue = "Ramya Rao",
                    ChangedBy = "Admin",
                    ChangedAtUtc = new DateTime(2026, 12, 17, 10, 0, 0, DateTimeKind.Utc)
                },
                new EmployeeHistory
                {
                    HistoryId = 2,
                    EmployeeId = 1,
                    Action = "Salary Changed",
                    OldValue = "50000",
                    NewValue = "60000",
                    ChangedBy = "Admin",
                    ChangedAtUtc = new DateTime(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc)
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var result = await service.GetEmployeeHistoryAsync(1);

            Assert.That(result, Has.Count.EqualTo(2));

            Assert.That(result[0].HistoryId, Is.EqualTo(2));
            Assert.That(result[0].Action, Is.EqualTo("Salary Changed"));
            Assert.That(result[0].OldValue, Is.EqualTo("50000"));
            Assert.That(result[0].NewValue, Is.EqualTo("60000"));
            Assert.That(result[0].ChangedBy, Is.EqualTo("Admin"));

            Assert.That(result[1].HistoryId, Is.EqualTo(1));
            Assert.That(result[1].Action, Is.EqualTo("Employee Created"));
        }

        [Test]
        public async Task GetEmployeeHistoryAsync_WhenNoHistoryExists_ReturnsEmptyList()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var result = await service.GetEmployeeHistoryAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetEmployeeHistoryAsync_ReturnsOnlySelectedEmployeeHistory()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.EmployeeHistories.AddRange(
                new EmployeeHistory
                {
                    HistoryId = 1,
                    EmployeeId = 1,
                    Action = "Employee Created",
                    NewValue = "Ramya Rao",
                    ChangedBy = "Admin",
                    ChangedAtUtc = DateTime.UtcNow
                },
                new EmployeeHistory
                {
                    HistoryId = 2,
                    EmployeeId = 2,
                    Action = "Employee Created",
                    NewValue = "Priya Sharma",
                    ChangedBy = "Admin",
                    ChangedAtUtc = DateTime.UtcNow
                }
            );

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var result = await service.GetEmployeeHistoryAsync(1);

            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].EmployeeId, Is.EqualTo(1));
            Assert.That(result[0].NewValue, Is.EqualTo("Ramya Rao"));
        }


        [Test]
        public async Task ExportEmployeesToExcelAsync_WhenEmployeesExist_ReturnsExcelFileWithEmployeeData()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department
                {
                    DepartmentId = 1,
                    DepartmentName = "IT"
                });

            context.Designations.Add(
                new Designation
                {
                    DesignationId = 1,
                    DesignationName = "Developer"
                });

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                Phone = "9876543210",
                JoiningDate = new DateTime(2024, 1, 15),
                Salary = 50000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1
            });

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var result = await service.ExportEmployeesToExcelAsync();

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Not.Empty);

            using var stream = new MemoryStream(result);
            using var workbook = new XLWorkbook(stream);

            var worksheet = workbook.Worksheet("Employees");

            Assert.That(worksheet.Cell(1, 1).GetString(), Is.EqualTo("Employee ID"));
            Assert.That(worksheet.Cell(1, 2).GetString(), Is.EqualTo("First Name"));
            Assert.That(worksheet.Cell(2, 1).GetValue<int>(), Is.EqualTo(1));
            Assert.That(worksheet.Cell(2, 2).GetString(), Is.EqualTo("Ramya"));
            Assert.That(worksheet.Cell(2, 3).GetString(), Is.EqualTo("Rao"));
            Assert.That(worksheet.Cell(2, 4).GetString(), Is.EqualTo("ramya@example.com"));
            Assert.That(worksheet.Cell(2, 8).GetString(), Is.EqualTo("IT"));
            Assert.That(worksheet.Cell(2, 9).GetString(), Is.EqualTo("Developer"));
            Assert.That(worksheet.Cell(2, 10).GetString(), Is.EqualTo("Active"));
        }


        [Test]
        public async Task ExportEmployeesToExcelAsync_WhenNoEmployeesExist_ReturnsExcelFileWithHeadersOnly()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            var result = await service.ExportEmployeesToExcelAsync();

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Not.Empty);

            using var stream = new MemoryStream(result);
            using var workbook = new XLWorkbook(stream);

            var worksheet = workbook.Worksheet("Employees");

            Assert.That(worksheet.Cell(1, 1).GetString(), Is.EqualTo("Employee ID"));
            Assert.That(worksheet.Cell(1, 2).GetString(), Is.EqualTo("First Name"));
            Assert.That(worksheet.Cell(1, 10).GetString(), Is.EqualTo("Status"));

            Assert.That(worksheet.Cell(2, 1).IsEmpty(), Is.True);
        }


        [Test]
        public async Task ExportEmployeesToPdfAsync_WhenEmployeesExist_ReturnsPdfFile()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            context.Departments.Add(
                new Department
                {
                    DepartmentId = 1,
                    DepartmentName = "IT"
                });

            context.Designations.Add(
                new Designation
                {
                    DesignationId = 1,
                    DesignationName = "Developer"
                });

            context.Employees.Add(new Employee
            {
                EmployeeId = 1,
                FirstName = "Ramya",
                LastName = "Rao",
                Email = "ramya@example.com",
                JoiningDate = new DateTime(2024, 1, 15),
                Salary = 50000,
                IsActive = true,
                DepartmentId = 1,
                DesignationId = 1
            });

            await context.SaveChangesAsync();

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            QuestPDF.Settings.License = LicenseType.Community;

            var result = await service.ExportEmployeesToPdfAsync();

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Not.Empty);

            // A valid PDF file starts with the %PDF signature.
            var pdfSignature = System.Text.Encoding.ASCII.GetString(
                result.Take(5).ToArray());

            Assert.That(pdfSignature, Is.EqualTo("%PDF-"));
        }


        [Test]
        public async Task ExportEmployeesToPdfAsync_WhenNoEmployeesExist_ReturnsValidPdf()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            var logger = new NullLogger<EmployeeService>();
            var service = new EmployeeService(context, logger);

            QuestPDF.Settings.License = LicenseType.Community;

            var result = await service.ExportEmployeesToPdfAsync();

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Not.Empty);

            var pdfSignature = System.Text.Encoding.ASCII.GetString(
                result.Take(5).ToArray());

            Assert.That(pdfSignature, Is.EqualTo("%PDF-"));
        }

    }
}
