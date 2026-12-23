using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace EmployeeManagement.Tests.TestControllers
{
    [ApiController]
    [Route("api/test-exceptions")]
    public class ExceptionTestController : ControllerBase
    {
        [HttpGet("bad-request")]
        public IActionResult BadRequestException()
        {
            throw new ArgumentException("Test bad request.");
        }

        [HttpGet("server-error")]
        public IActionResult ServerError()
        {
            throw new InvalidOperationException("Test server error.");
        }
        [HttpGet("not-found")]
        public IActionResult NotFoundException()
        {
            throw new KeyNotFoundException("Test resource not found.");
        }

        [HttpGet("forbidden")]
        public IActionResult ForbiddenException()
        {
            throw new UnauthorizedAccessException("Test unauthorized access.");
        }
    }
}
