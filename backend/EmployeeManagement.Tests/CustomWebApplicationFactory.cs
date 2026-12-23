using EmployeeManagement.API;
using EmployeeManagement.API.Data;
using EmployeeManagement.Tests.TestControllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EmployeeManagement.Tests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName =
            $"EmployeeIntegrationTestDb_{Guid.NewGuid()}";
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                var testSettings = new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "EmployeeManagementTestSecretKey123456789",
                    ["Jwt:Issuer"] = "EmployeeManagementTest",
                    ["Jwt:Audience"] = "EmployeeManagementTestUsers"
                };

                config.AddInMemoryCollection(testSettings);
            });

            builder.ConfigureServices(services =>
            {
                services.AddControllers().AddApplicationPart(typeof(ExceptionTestController).Assembly);
                services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();

                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<ApplicationDbContext>();

                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase(_databaseName);
                });
            });
        }
    }
}