// Controllers/EmployeesController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using EmployeeApi.Models;
using EmployeeApi.Services;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeesController(IEmployeeService service)
        {
            _service = service;
        }

        // ── POST /api/employees ───────────────────
        [HttpPost]
        [EnableRateLimiting("create-employee")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> Create(
            [FromBody] EmployeeCreateDto dto)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            // Check email already exists
            if (await _service.EmailExistsAsync(dto.Email))
                return BadRequest(ApiResponse<string>.Fail(
                    $"Email '{dto.Email}' is already registered"));

            var employee = await _service.CreateAsync(dto);

            return StatusCode(201,
                ApiResponse<Employee>.Ok(
                    employee,
                    "Employee created successfully"));
        }

        // ── GET /api/employees ────────────────────
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? department)
        {
            var employees = await _service.GetAllAsync(department);

            return Ok(ApiResponse<List<Employee>>.Ok(
                employees,
                $"{employees.Count} employee(s) found"));
        }

        // ── GET /api/employees/{id} ───────────────
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _service.GetByIdAsync(id);

            if (employee == null)
                return NotFound(ApiResponse<string>.Fail(
                    $"Employee with ID {id} not found"));

            return Ok(ApiResponse<Employee>.Ok(
                employee,
                "Employee found"));
        }

        // ── PUT /api/employees/{id} ───────────────
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] EmployeeUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            var employee = await _service.UpdateAsync(id, dto);

            if (employee == null)
                return NotFound(ApiResponse<string>.Fail(
                    $"Employee with ID {id} not found"));

            return Ok(ApiResponse<Employee>.Ok(
                employee,
                "Employee updated successfully"));
        }

     // ── DELETE /api/employees/{id} ────────────
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound(ApiResponse<string>.Fail(
                    $"Employee with ID {id} not found"));

            return Ok(ApiResponse<string>.Ok(
                $"Employee {id} deleted",
                "Employee deleted successfully"));
        }
    }
}