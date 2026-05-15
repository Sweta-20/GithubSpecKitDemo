using GitHubSpecKitDemo.DTOs;
using GitHubSpecKitDemo.Models;
using GitHubSpecKitDemo.Repositories;

namespace GitHubSpecKitDemo.Services;

/// <summary>
/// Contains all business rules for employee management.
/// Mapping between domain entities and DTOs happens here so
/// neither the repository nor the controller needs to know about the other's shape.
/// </summary>
public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        var employees = await _repository.GetAllAsync();
        return employees.Select(ToDto);
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);
        return employee is null ? null : ToDto(employee);
    }

    public async Task<ServiceResult<EmployeeDto>> CreateAsync(CreateEmployeeDto dto)
    {
        // Business rule: email must be unique across all employees
        var existing = await _repository.GetByEmailAsync(dto.Email);
        if (existing is not null)
            return ServiceResult<EmployeeDto>.Fail($"An employee with email '{dto.Email}' already exists.");

        var employee = new Employee
        {
            Name       = dto.Name.Trim(),
            Email      = dto.Email.Trim().ToLower(),
            Department = dto.Department.Trim(),
            CreatedAt  = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(employee);
        return ServiceResult<EmployeeDto>.Ok(ToDto(created));
    }

    public async Task<ServiceResult<EmployeeDto>> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
            return ServiceResult<EmployeeDto>.Fail($"Employee with Id {id} was not found.");

        // Business rule: updated email must not conflict with another employee
        var emailOwner = await _repository.GetByEmailAsync(dto.Email);
        if (emailOwner is not null && emailOwner.Id != id)
            return ServiceResult<EmployeeDto>.Fail($"Email '{dto.Email}' is already in use by another employee.");

        existing.Name       = dto.Name.Trim();
        existing.Email      = dto.Email.Trim().ToLower();
        existing.Department = dto.Department.Trim();

        var updated = await _repository.UpdateAsync(existing);
        return ServiceResult<EmployeeDto>.Ok(ToDto(updated!));
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);

    // ── Mapping helper ──────────────────────────────────────────────────────────
    private static EmployeeDto ToDto(Employee e) => new()
    {
        Id         = e.Id,
        Name       = e.Name,
        Email      = e.Email,
        Department = e.Department,
        CreatedAt  = e.CreatedAt
    };
}
