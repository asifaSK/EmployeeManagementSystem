using EmployeeManagement.API.DTOs.Designation;
using EmployeeManagement.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace EmployeeManagement.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {
        private readonly IDesignationService _designationService;

        public DesignationController(
            IDesignationService designationService)
        {
            _designationService = designationService;
        }

        // GET: api/Designation
        [HttpGet]
        public async Task<IActionResult> GetAllDesignations()
        {
            var designations =
                await _designationService.GetAllDesignationsAsync();

            return Ok(designations);
        }

        // GET: api/Designation/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDesignationById(int id)
        {
            var designation =
                await _designationService.GetDesignationByIdAsync(id);

            if (designation == null)
                return NotFound(new
                {
                    message = "Designation not found."
                });

            return Ok(designation);
        }

        // POST: api/Designation
        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateDesignation(
            CreateDesignationDto dto)
        {
            try
            {
                var designation =
                    await _designationService.CreateDesignationAsync(dto);

                return CreatedAtAction(
                    nameof(GetDesignationById),
                    new { id = designation.DesignationId },
                    designation);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        // PUT: api/Designation/1
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDesignation(
            int id,
            UpdateDesignationDto dto)
        {
            try
            {
                var designation =
                    await _designationService.UpdateDesignationAsync(id, dto);

                if (designation == null)
                {
                    return NotFound(new
                    {
                        message = "Designation not found."
                    });
                }

                return Ok(designation);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        // DELETE: api/Designation/1
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDesignation(int id)
        {
            try
            {
                var result =
                    await _designationService.DeleteDesignationAsync(id);

                if (!result)
                    return NotFound(new
                    {
                        message = "Designation not found."
                    });

                return Ok(new
                {
                    message = "Designation deleted successfully."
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
