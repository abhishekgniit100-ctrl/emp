using EmployeeApi.Data;
using EmployeeApi.DTOs;
using EmployeeApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    public EmployeesController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    /// <summary>
    /// Get paged list of employees with optional search and filters.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<EmployeeDto>>> GetEmployees(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] int? departmentId = null,
        [FromQuery] bool? isActive = null)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Employees
            .Include(e => e.Department)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(e =>
                e.FirstName.ToLower().Contains(term) ||
                e.LastName.ToLower().Contains(term) ||
                e.Email.ToLower().Contains(term) ||
                e.PhoneNumber.Contains(term));
        }

        if (departmentId.HasValue)
            query = query.Where(e => e.DepartmentId == departmentId.Value);

        if (isActive.HasValue)
            query = query.Where(e => e.IsActive == isActive.Value);

        var totalCount = await query.CountAsync();

        var employees = await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = employees.Select(MapToDto).ToList();

        return Ok(new PagedResult<EmployeeDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
    {
        var employee = await _db.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee is null)
            return NotFound(new { message = $"Employee with id {id} not found." });

        return Ok(MapToDto(employee));
    }

    /// <summary>Admin only — add employee.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [RequestSizeLimit(MaxFileSize + 1024 * 100)]
    public async Task<ActionResult<EmployeeDto>> CreateEmployee([FromForm] EmployeeFormDto form)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        if (!await _db.Departments.AnyAsync(d => d.Id == form.DepartmentId))
            return BadRequest(new { message = "Invalid department." });

        if (await _db.Employees.AnyAsync(e => e.Email == form.Email))
            return Conflict(new { message = "An employee with this email already exists." });

        var employee = new Employee
        {
            FirstName = form.FirstName.Trim(),
            LastName = form.LastName.Trim(),
            Email = form.Email.Trim(),
            PhoneNumber = form.PhoneNumber.Trim(),
            Salary = form.Salary,
            DepartmentId = form.DepartmentId,
            IsActive = form.IsActive,
            DateOfJoining = form.DateOfJoining == default ? DateTime.UtcNow : form.DateOfJoining,
            Address = form.Address?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        if (form.ProfilePhoto is not null)
        {
            var saveResult = await SaveProfilePhotoAsync(form.ProfilePhoto);
            if (saveResult.Error is not null)
                return BadRequest(new { message = saveResult.Error });
            employee.ProfilePhotoPath = saveResult.RelativePath;
        }

        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        await _db.Entry(employee).Reference(e => e.Department).LoadAsync();
        var dto = MapToDto(employee);
        return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, dto);
    }

    /// <summary>Admin only — edit employee.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    [RequestSizeLimit(MaxFileSize + 1024 * 100)]
    public async Task<ActionResult<EmployeeDto>> UpdateEmployee(int id, [FromForm] EmployeeFormDto form)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var employee = await _db.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee is null)
            return NotFound(new { message = $"Employee with id {id} not found." });

        if (!await _db.Departments.AnyAsync(d => d.Id == form.DepartmentId))
            return BadRequest(new { message = "Invalid department." });

        if (await _db.Employees.AnyAsync(e => e.Email == form.Email && e.Id != id))
            return Conflict(new { message = "An employee with this email already exists." });

        employee.FirstName = form.FirstName.Trim();
        employee.LastName = form.LastName.Trim();
        employee.Email = form.Email.Trim();
        employee.PhoneNumber = form.PhoneNumber.Trim();
        employee.Salary = form.Salary;
        employee.DepartmentId = form.DepartmentId;
        employee.IsActive = form.IsActive;
        employee.DateOfJoining = form.DateOfJoining == default ? employee.DateOfJoining : form.DateOfJoining;
        employee.Address = form.Address?.Trim();
        employee.UpdatedAt = DateTime.UtcNow;

        if (form.ProfilePhoto is not null)
        {
            var saveResult = await SaveProfilePhotoAsync(form.ProfilePhoto);
            if (saveResult.Error is not null)
                return BadRequest(new { message = saveResult.Error });

            DeleteProfilePhoto(employee.ProfilePhotoPath);
            employee.ProfilePhotoPath = saveResult.RelativePath;
        }

        await _db.SaveChangesAsync();
        await _db.Entry(employee).Reference(e => e.Department).LoadAsync();
        return Ok(MapToDto(employee));
    }

    /// <summary>Admin only — delete employee.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await _db.Employees.FindAsync(id);
        if (employee is null)
            return NotFound(new { message = $"Employee with id {id} not found." });

        DeleteProfilePhoto(employee.ProfilePhotoPath);
        _db.Employees.Remove(employee);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<(string? RelativePath, string? Error)> SaveProfilePhotoAsync(IFormFile file)
    {
        if (file.Length == 0)
            return (null, "Profile photo file is empty.");

        if (file.Length > MaxFileSize)
            return (null, "Profile photo must be 5 MB or smaller.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            return (null, "Only .jpg, .jpeg, .png, .gif, and .webp files are allowed.");

        var uploadsRoot = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "uploads");
        Directory.CreateDirectory(uploadsRoot);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var physicalPath = Path.Combine(uploadsRoot, fileName);

        await using var stream = new FileStream(physicalPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return ($"uploads/{fileName}", null);
    }

    private void DeleteProfilePhoto(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return;

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var physicalPath = Path.Combine(webRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(physicalPath))
            System.IO.File.Delete(physicalPath);
    }

    private static EmployeeDto MapToDto(Employee e) => new()
    {
        Id = e.Id,
        FirstName = e.FirstName,
        LastName = e.LastName,
        Email = e.Email,
        PhoneNumber = e.PhoneNumber,
        Salary = e.Salary,
        ProfilePhotoPath = e.ProfilePhotoPath,
        ProfilePhotoUrl = string.IsNullOrWhiteSpace(e.ProfilePhotoPath) ? null : $"/{e.ProfilePhotoPath}",
        DepartmentId = e.DepartmentId,
        DepartmentName = e.Department?.Name,
        IsActive = e.IsActive,
        DateOfJoining = e.DateOfJoining,
        Address = e.Address,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}
