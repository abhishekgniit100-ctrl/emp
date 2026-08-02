using EmployeeApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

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

        modelBuilder.Entity<AdminUser>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // Ensure AdminUsers table exists when DB was created before auth was added
        await db.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID(N'[dbo].[AdminUsers]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[AdminUsers] (
                    [Id] int NOT NULL IDENTITY,
                    [Username] nvarchar(100) NOT NULL,
                    [PasswordHash] nvarchar(500) NOT NULL,
                    [Role] nvarchar(50) NOT NULL,
                    CONSTRAINT [PK_AdminUsers] PRIMARY KEY ([Id])
                );
                CREATE UNIQUE INDEX [IX_AdminUsers_Username] ON [dbo].[AdminUsers] ([Username]);
            END
            """);

        if (!await db.AdminUsers.AnyAsync(u => u.Username == "admin"))
        {
            var admin = new AdminUser
            {
                Username = "admin",
                Role = "Admin"
            };
            var hasher = new PasswordHasher<AdminUser>();
            admin.PasswordHash = hasher.HashPassword(admin, "admin");
            db.AdminUsers.Add(admin);
            await db.SaveChangesAsync();
        }
    }
}
