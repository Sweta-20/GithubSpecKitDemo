namespace GitHubSpecKitDemo.Models;

/// <summary>
/// Core domain entity representing an employee.
/// </summary>
public class Employee
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
