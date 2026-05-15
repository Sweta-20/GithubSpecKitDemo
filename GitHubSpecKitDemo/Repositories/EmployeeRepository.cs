using GitHubSpecKitDemo.Data;
using GitHubSpecKitDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace GitHubSpecKitDemo.Repositories;

/// <summary>
/// EF Core implementation of IEmployeeRepository.
/// All database I/O is async to avoid blocking the thread pool.
/// </summary>
public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
        => await _context.Employees.AsNoTracking().ToListAsync();

    public async Task<Employee?> GetByIdAsync(int id)
        => await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);

    public async Task<Employee?> GetByEmailAsync(string email)
        => await _context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Email.ToLower() == email.ToLower());

    public async Task<Employee> CreateAsync(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task<Employee?> UpdateAsync(Employee employee)
    {
        var existing = await _context.Employees.FindAsync(employee.Id);
        if (existing is null) return null;

        existing.Name       = employee.Name;
        existing.Email      = employee.Email;
        existing.Department = employee.Department;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Employees.FindAsync(id);
        if (existing is null) return false;

        _context.Employees.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
