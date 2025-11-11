using HRMS.DTOs;
using HRMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace HRMS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    private readonly ILogger<EmployeeController> _logger;

    public EmployeeController(IEmployeeService employeeService, ILogger<EmployeeController> logger)
    {
        _employeeService = employeeService;
        _logger = logger;
    }

    // --- BƯỚC 4: THÊM PHƯƠNG THỨC [HttpPut] NÀY ---
    /// <summary>
    /// Update employee information (UC-13)
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var updatedEmployee = await _employeeService.UpdateEmployeeAsync(id, updateDto);

            if (updatedEmployee == null)
            {
                _logger.LogWarning("Employee with ID {Id} not found for update.", id);
                return NotFound(new { message = $"Employee with ID {id} not found." });
            }

            // Trả về 200 OK (hoặc 204 NoContent nếu không trả về body)
            return Ok(updatedEmployee);
        }
        catch (Exception ex)
        {
            // Xử lý lỗi trùng lặp (ví dụ: đổi email sang email đã tồn tại)
            if (ex.InnerException != null && ex.InnerException.Message.Contains("duplicate key"))
            {
                _logger.LogWarning(ex, "Duplicate key error while updating employee {Id}.", id);
                return Conflict(new { message = "Email already exists." });
            }

            _logger.LogError(ex, "Error occurred while updating employee {Id}", id);
            return StatusCode(500, new { message = "An error occurred while processing your request." });
        }
    }


    /// <summary>
    /// Create a new employee (UC-12)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> CreateEmployee([FromBody] CreateEmployeeDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var newEmployee = await _employeeService.CreateEmployeeAsync(createDto);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = newEmployee.Id }, newEmployee);
        }
        catch (Exception ex)
        {
            if (ex.InnerException != null && ex.InnerException.Message.Contains("duplicate key"))
            {
                _logger.LogWarning(ex, "Duplicate key error while creating employee.");
                return Conflict(new { message = "Username or Email already exists." });
            }

            _logger.LogError(ex, "Error occurred while creating a new employee");
            return StatusCode(500, new { message = "An error occurred while processing your request." });
        }
    }

    /// <summary>
    /// Get all employees with OData support
    /// </summary>
    [HttpGet]
    [EnableQuery(MaxTop = 100, AllowedQueryOptions = AllowedQueryOptions.All)]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAllEmployees()
    {
        try
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            return Ok(employees.AsQueryable());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting all employees");
            return StatusCode(500, new { message = "An error occurred while processing your request." });
        }
    }

    /// <summary>
    /// Get employee by ID (UC-11)
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> GetEmployeeById(int id)
    {
        try
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return NotFound(new { message = $"Employee with ID {id} not found." });
            }
            return Ok(employee);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting employee with ID {Id}", id);
            return StatusCode(500, new { message = "An error occurred while processing your request." });
        }
    }

    /// <summary>
    /// Get employees by department ID
    /// </summary>
    [HttpGet("department/{departmentId}")]
    [EnableQuery(MaxTop = 100, AllowedQueryOptions = AllowedQueryOptions.All)]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployeesByDepartment(int departmentId)
    {
        try
        {
            var employees = await _employeeService.GetEmployeesByDepartmentIdAsync(departmentId);
            return Ok(employees.AsQueryable());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting employees for department {DepartmentId}", departmentId);
            return StatusCode(500, new { message = "An error occurred while processing your request." });
        }
    }
}