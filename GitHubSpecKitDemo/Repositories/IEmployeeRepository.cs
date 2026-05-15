using GitHubSpecKitDemo.Models;

namespace GitHubSpecKitDemo.Repositories;

/// <summary>
/// Contract for employee data access. Keeps the service layer
/// independent of any specific storage technology.
/// </summary>
public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee?> GetByEmailAsync(string email);
    Task<Employee> CreateAsync(Employee employee);
    Task<Employee?> UpdateAsync(Employee employee);
    Task<bool> DeleteAsync(int id);
}
