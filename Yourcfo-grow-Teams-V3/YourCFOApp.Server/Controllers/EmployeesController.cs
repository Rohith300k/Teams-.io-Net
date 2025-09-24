using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YourCFOApp.Server.Data;
using YourCFOApp.Shared.DTOs;
using YourCFOApp.Shared.Models;

namespace YourCFOApp.Server.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(AppDbContext context, ILogger<EmployeesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Employee-accessible route for team data (for MainApp)
    [HttpGet("employees")]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
    {
        try
        {
            var employees = await _context.Employees
                .Where(e => e.IsActive)
                .OrderBy(e => e.Name)
                .ToListAsync();

            var employeeDtos = employees.Select(MapToEmployeeDto).ToList();
            return Ok(employeeDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch employees");
            return StatusCode(500, new { error = "Failed to fetch employees" });
        }
    }

    // Admin-only route for full employee list
    [HttpGet("admin/employees")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAllEmployees()
    {
        try
        {
            var employees = await _context.Employees
                .OrderBy(e => e.Name)
                .ToListAsync();

            var employeeDtos = employees.Select(MapToEmployeeDto).ToList();
            return Ok(employeeDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch employees");
            return StatusCode(500, new { error = "Failed to fetch employees" });
        }
    }

    [HttpGet("employees/{id}")]
    public async Task<ActionResult<EmployeeDto>> GetEmployee(string id)
    {
        try
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound(new { error = "Employee not found" });
            }

            // Only admins or the employee themselves can view detailed employee info
            var currentEmployeeId = User.FindFirst("EmployeeId")?.Value;
            var isAdmin = User.IsInRole("admin");

            if (!isAdmin && currentEmployeeId != id)
            {
                return Forbid("Access denied: can only view your own profile");
            }

            var employeeDto = MapToEmployeeDto(employee);

            // Redact sensitive fields for non-admin users viewing their own profile
            if (!isAdmin)
            {
                employeeDto.PhoneNumber = "***REDACTED***";
            }

            return Ok(employeeDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch employee {EmployeeId}", id);
            return StatusCode(500, new { error = "Failed to fetch employee" });
        }
    }

    [HttpPost("employees")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<EmployeeDto>> CreateEmployee([FromBody] CreateEmployeeDto createEmployeeDto)
    {
        try
        {
            // Check if phone number already exists
            var existingEmployee = await _context.Employees
                .FirstOrDefaultAsync(e => e.PhoneNumber == createEmployeeDto.PhoneNumber);

            if (existingEmployee != null)
            {
                return BadRequest(new { error = "Employee with this phone number already exists" });
            }

            var employee = new Employee
            {
                Id = Guid.NewGuid().ToString(),
                Name = createEmployeeDto.Name,
                PhoneNumber = createEmployeeDto.PhoneNumber,
                Department = createEmployeeDto.Department,
                IsActive = createEmployeeDto.IsActive,
                TelegramChatId = createEmployeeDto.TelegramChatId,
                TelegramUsername = createEmployeeDto.TelegramUsername,
                ProfilePhoto = createEmployeeDto.ProfilePhoto,
                MobileNumber = createEmployeeDto.MobileNumber,
                OutlookEmail = createEmployeeDto.OutlookEmail,
                WhatsappNumber = createEmployeeDto.WhatsappNumber,
                Designation = createEmployeeDto.Designation,
                ManagerId = createEmployeeDto.ManagerId,
                OnboardingCompleted = createEmployeeDto.OnboardingCompleted,
                CreatedAt = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var employeeDto = MapToEmployeeDto(employee);
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employeeDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create employee");
            return StatusCode(500, new { error = "Failed to create employee" });
        }
    }

    [HttpPut("employees/{id}")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<EmployeeDto>> UpdateEmployee(string id, [FromBody] UpdateEmployeeDto updateEmployeeDto)
    {
        try
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound(new { error = "Employee not found" });
            }

            // Check if phone number already exists for another employee
            if (!string.IsNullOrEmpty(updateEmployeeDto.PhoneNumber))
            {
                var existingEmployee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.PhoneNumber == updateEmployeeDto.PhoneNumber && e.Id != id);

                if (existingEmployee != null)
                {
                    return BadRequest(new { error = "Another employee with this phone number already exists" });
                }
            }

            // Update properties
            if (!string.IsNullOrEmpty(updateEmployeeDto.Name))
                employee.Name = updateEmployeeDto.Name;
            if (!string.IsNullOrEmpty(updateEmployeeDto.PhoneNumber))
                employee.PhoneNumber = updateEmployeeDto.PhoneNumber;
            if (!string.IsNullOrEmpty(updateEmployeeDto.Department))
                employee.Department = updateEmployeeDto.Department;
            if (updateEmployeeDto.IsActive.HasValue)
                employee.IsActive = updateEmployeeDto.IsActive.Value;
            if (updateEmployeeDto.TelegramChatId != null)
                employee.TelegramChatId = updateEmployeeDto.TelegramChatId;
            if (updateEmployeeDto.TelegramUsername != null)
                employee.TelegramUsername = updateEmployeeDto.TelegramUsername;
            if (updateEmployeeDto.ProfilePhoto != null)
                employee.ProfilePhoto = updateEmployeeDto.ProfilePhoto;
            if (updateEmployeeDto.MobileNumber != null)
                employee.MobileNumber = updateEmployeeDto.MobileNumber;
            if (updateEmployeeDto.OutlookEmail != null)
                employee.OutlookEmail = updateEmployeeDto.OutlookEmail;
            if (updateEmployeeDto.WhatsappNumber != null)
                employee.WhatsappNumber = updateEmployeeDto.WhatsappNumber;
            if (updateEmployeeDto.Designation != null)
                employee.Designation = updateEmployeeDto.Designation;
            if (updateEmployeeDto.ManagerId != null)
                employee.ManagerId = updateEmployeeDto.ManagerId;
            if (updateEmployeeDto.OnboardingCompleted.HasValue)
                employee.OnboardingCompleted = updateEmployeeDto.OnboardingCompleted.Value;

            await _context.SaveChangesAsync();

            var employeeDto = MapToEmployeeDto(employee);
            return Ok(employeeDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update employee {EmployeeId}", id);
            return StatusCode(500, new { error = "Failed to update employee" });
        }
    }

    private static EmployeeDto MapToEmployeeDto(Employee employee)
    {
        return new EmployeeDto
        {
            Id = employee.Id,
            Name = employee.Name,
            PhoneNumber = employee.PhoneNumber,
            Department = employee.Department,
            IsActive = employee.IsActive,
            TelegramChatId = employee.TelegramChatId,
            TelegramUsername = employee.TelegramUsername,
            ProfilePhoto = employee.ProfilePhoto,
            MobileNumber = employee.MobileNumber,
            OutlookEmail = employee.OutlookEmail,
            WhatsappNumber = employee.WhatsappNumber,
            Designation = employee.Designation,
            ManagerId = employee.ManagerId,
            OnboardingCompleted = employee.OnboardingCompleted,
            CreatedAt = employee.CreatedAt
        };
    }
}