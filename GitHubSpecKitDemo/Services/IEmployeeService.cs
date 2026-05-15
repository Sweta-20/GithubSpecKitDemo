using GitHubSpecKitDemo.DTOs;

namespace GitHubSpecKitDemo.Services;

/// <summary>
/// Business logic contract for employee management.
/// Returns a discriminated result type so the controller can map outcomes
/// to the correct HTTP status codes without coupling to exceptions.
/// </summary>
public interface IEmployeeService
{
    Task<IEnumerable<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<ServiceResult<EmployeeDto>> CreateAsync(CreateEmployeeDto dto);
    Task<ServiceResult<EmployeeDto>> UpdateAsync(int id, UpdateEmployeeDto dto);
    Task<bool> DeleteAsync(int id);
}

/// <summary>
/// Lightweight result wrapper to communicate success/failure + optional error message
/// without throwing exceptions for expected business-rule violations.
/// </summary>
public record ServiceResult<T>(bool Success, T? Data = default, string? Error = null)
{
    public static ServiceResult<T> Ok(T data) => new(true, data);
    public static ServiceResult<T> Fail(string error) => new(false, default, error);
}
