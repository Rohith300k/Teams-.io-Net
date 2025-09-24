using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using YourCFOApp.Server.Data;
using YourCFOApp.Shared.Models;
using System.Security.Claims;

namespace YourCFOApp.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmployeesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        try
        {
            var employees = await _context.Employees
                .Where(e => e.IsActive)
                .Select(e => new
                {
                    id = e.Id,
                    name = e.Name,
                    department = e.Department,
                    designation = e.Designation,
                    profilePhoto = e.ProfilePhoto,
                    isActive = e.IsActive
                })
                .ToListAsync();

            return Ok(employees);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to fetch employees" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(string id)
    {
        try
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return NotFound(new { error = "Employee not found" });
            }

            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("admin");

            // Only admins or the employee themselves can view detailed info
            if (!isAdmin && currentUserId != id)
            {
                return Forbid("Access denied: can only view your own profile");
            }

            // For non-admin users viewing their own profile, redact sensitive fields
            if (!isAdmin)
            {
                return Ok(new
                {
                    id = employee.Id,
                    name = employee.Name,
                    department = employee.Department,
                    designation = employee.Designation,
                    profilePhoto = employee.ProfilePhoto,
                    mobileNumber = employee.MobileNumber,
                    outlookEmail = employee.OutlookEmail,
                    isActive = employee.IsActive,
                    onboardingCompleted = employee.OnboardingCompleted,
                    createdAt = employee.CreatedAt
                });
            }

            return Ok(employee);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to fetch employee" });
        }
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeRequest request)
    {
        try
        {
            // Check if phone number already exists
            var existingEmployee = await _context.Employees
                .FirstOrDefaultAsync(e => e.PhoneNumber == request.PhoneNumber);

            if (existingEmployee != null)
            {
                return BadRequest(new { error = "Employee with this phone number already exists" });
            }

            var employee = new Employee
            {
                Id = Guid.NewGuid().ToString(),
                Name = request.Name,
                PhoneNumber = request.PhoneNumber,
                Department = request.Department,
                Designation = request.Designation,
                MobileNumber = request.MobileNumber,
                OutlookEmail = request.OutlookEmail,
                WhatsappNumber = request.WhatsappNumber,
                ManagerId = request.ManagerId,
                IsActive = true,
                OnboardingCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to create employee" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> UpdateEmployee(string id, [FromBody] UpdateEmployeeRequest request)
    {
        try
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return NotFound(new { error = "Employee not found" });
            }

            // Check if phone number is being changed and if it conflicts
            if (request.PhoneNumber != employee.PhoneNumber)
            {
                var existingEmployee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.PhoneNumber == request.PhoneNumber && e.Id != id);

                if (existingEmployee != null)
                {
                    return BadRequest(new { error = "Another employee with this phone number already exists" });
                }
            }

            employee.Name = request.Name;
            employee.PhoneNumber = request.PhoneNumber;
            employee.Department = request.Department;
            employee.Designation = request.Designation ?? employee.Designation;
            employee.MobileNumber = request.MobileNumber ?? employee.MobileNumber;
            employee.OutlookEmail = request.OutlookEmail ?? employee.OutlookEmail;
            employee.WhatsappNumber = request.WhatsappNumber ?? employee.WhatsappNumber;
            employee.ManagerId = request.ManagerId ?? employee.ManagerId;
            employee.IsActive = request.IsActive ?? employee.IsActive;

            await _context.SaveChangesAsync();

            return Ok(employee);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to update employee" });
        }
    }

    [HttpGet("admin")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> GetAllEmployeesAdmin()
    {
        try
        {
            var employees = await _context.Employees
                .Include(e => e.Manager)
                .Include(e => e.Subordinates)
                .ToListAsync();

            return Ok(employees);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to fetch employees" });
        }
    }
}

public class CreateEmployeeRequest
{
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string? Designation { get; set; }
    public string? MobileNumber { get; set; }
    public string? OutlookEmail { get; set; }
    public string? WhatsappNumber { get; set; }
    public string? ManagerId { get; set; }
}

public class UpdateEmployeeRequest : CreateEmployeeRequest
{
    public bool? IsActive { get; set; }
}