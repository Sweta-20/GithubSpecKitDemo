using GitHubSpecKitDemo.DTOs;
using GitHubSpecKitDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace GitHubSpecKitDemo.Controllers;

/// <summary>
/// RESTful endpoint for managing employees.
/// The controller is intentionally thin — all business logic lives in IEmployeeService.
/// </summary>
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

    // GET api/employees
    /// <summary>Returns all employees.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EmployeeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _service.GetAllAsync();
        return Ok(employees);
    }

    // GET api/employees/{id}
    /// <summary>Returns a single employee by Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _service.GetByIdAsync(id);
        return employee is null
            ? NotFound(new { message = $"Employee with Id {id} was not found." })
            : Ok(employee);
    }

    // POST api/employees
    /// <summary>Creates a new employee.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        var result = await _service.CreateAsync(dto);
        if (!result.Success)
            return Conflict(new { message = result.Error });

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    // PUT api/employees/{id}
    /// <summary>Fully updates an existing employee.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return result.Success
            ? Ok(result.Data)
            : result.Error!.Contains("not found", StringComparison.OrdinalIgnoreCase)
                ? NotFound(new { message = result.Error })
                : Conflict(new { message = result.Error });
    }

    // DELETE api/employees/{id}
    /// <summary>Deletes an employee.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        return deleted
            ? NoContent()
            : NotFound(new { message = $"Employee with Id {id} was not found." });
    }
}
