using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Human Resources", Description = "HR and people operations" },
            new Department { Id = 2, Name = "Engineering", Description = "Software and product engineering" },
            new Department { Id = 3, Name = "Finance", Description = "Accounting and finance" },
            new Department { Id = 4, Name = "Sales", Description = "Sales and business development" },
            new Department { Id = 5, Name = "Marketing", Description = "Brand and marketing" },
            new Department { Id = 6, Name = "Operations", Description = "Business operations" }
        );

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Email)
            .IsUnique();
    }
}
