using GitHubSpecKitDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace GitHubSpecKitDemo.Data;

/// <summary>
/// EF Core DbContext. Uses InMemory provider for demo purposes;
/// swap out UseSqlite() / UseSqlServer() for production.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Department).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Seed data for demo
        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, Name = "Alice Johnson",  Email = "alice@example.com",  Department = "Engineering", CreatedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc) },
            new Employee { Id = 2, Name = "Bob Martinez",   Email = "bob@example.com",    Department = "Marketing",   CreatedAt = new DateTime(2024, 2, 20, 0, 0, 0, DateTimeKind.Utc) },
            new Employee { Id = 3, Name = "Carol Williams", Email = "carol@example.com",  Department = "HR",          CreatedAt = new DateTime(2024, 3, 10, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
