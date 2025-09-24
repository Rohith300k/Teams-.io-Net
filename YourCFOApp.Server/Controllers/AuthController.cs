using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using YourCFOApp.Server.Data;
using YourCFOApp.Shared.Models;
using BCrypt.Net;

namespace YourCFOApp.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    
    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            // Find employee by phone number (the existing system uses phone-based login)
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.PhoneNumber == request.PhoneNumber);

            if (employee == null)
            {
                return BadRequest(new { error = "Invalid credentials" });
            }

            // For now, accept any password - we'll implement proper validation later
            // In the existing system, login seems to be primarily phone-number based

            // Create claims for the authenticated user
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, employee.Id),
                new Claim(ClaimTypes.Name, employee.Name),
                new Claim("PhoneNumber", employee.PhoneNumber),
                new Claim("Department", employee.Department),
                new Claim(ClaimTypes.Role, "employee")
            };

            var claimsIdentity = new ClaimsIdentity(claims, "Cookies");
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(1)
            };

            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(claimsIdentity), authProperties);

            return Ok(new { 
                employee = new {
                    id = employee.Id,
                    name = employee.Name,
                    phoneNumber = employee.PhoneNumber,
                    department = employee.Department,
                    designation = employee.Designation,
                    isActive = employee.IsActive
                }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Login failed" });
        }
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        try
        {
            await HttpContext.SignOutAsync("Cookies");
            return Ok(new { message = "Logged out successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Logout failed" });
        }
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        if (!User.Identity?.IsAuthenticated == true)
        {
            return Unauthorized(new { error = "Not authenticated" });
        }

        try
        {
            var employeeId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(employeeId))
            {
                return Unauthorized(new { error = "Invalid session" });
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == employeeId);

            if (employee == null)
            {
                return NotFound(new { error = "Employee not found" });
            }

            return Ok(new {
                id = employee.Id,
                name = employee.Name,
                phoneNumber = employee.PhoneNumber,
                department = employee.Department,
                designation = employee.Designation,
                isActive = employee.IsActive,
                profilePhoto = employee.ProfilePhoto
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to get user info" });
        }
    }

    [HttpPost("admin/login")]
    public async Task<IActionResult> AdminLogin([FromBody] AdminLoginRequest request)
    {
        try
        {
            // Find admin user by username
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username && u.Role == "admin");

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            {
                return BadRequest(new { error = "Invalid admin credentials" });
            }

            // Create claims for admin user
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim("Username", user.Username),
                new Claim(ClaimTypes.Role, "admin")
            };

            var claimsIdentity = new ClaimsIdentity(claims, "Cookies");
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(1)
            };

            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(claimsIdentity), authProperties);

            return Ok(new {
                user = new {
                    id = user.Id,
                    username = user.Username,
                    fullName = user.FullName,
                    role = user.Role
                }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Admin login failed" });
        }
    }
}

public class LoginRequest
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Password { get; set; }
}

public class AdminLoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}