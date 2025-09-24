using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using YourCFOApp.Server.Data;
using YourCFOApp.Shared.DTOs;

namespace YourCFOApp.Server.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext context, ILogger<AuthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] EmployeeLoginDto loginDto)
    {
        try
        {
            // Look for employee by phone number (employee authentication)
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.PhoneNumber == loginDto.PhoneNumber && e.IsActive);

            if (employee != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, employee.Id),
                    new Claim(ClaimTypes.Name, employee.Name),
                    new Claim("EmployeeId", employee.Id),
                    new Claim("Department", employee.Department),
                    new Claim("PhoneNumber", employee.PhoneNumber)
                };

                // Check if this is an admin employee - first check database for admin role
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == employee.PhoneNumber || u.Email == employee.OutlookEmail);
                
                var isAdmin = false;
                if (user != null && (user.Role == "admin" || user.Role == "team_lead"))
                {
                    isAdmin = true;
                }
                else
                {
                    // Fallback to phone-based admin detection for backwards compatibility
                    isAdmin = employee.PhoneNumber == "6304079325" || employee.Name.Contains("Administrator");
                }
                
                if (isAdmin)
                {
                    claims.Add(new Claim(ClaimTypes.Role, "admin"));
                }
                else
                {
                    claims.Add(new Claim(ClaimTypes.Role, "employee"));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity), authProperties);

                var employeeDto = MapToEmployeeDto(employee);

                return Ok(new LoginResponseDto
                {
                    Success = true,
                    Message = "Login successful",
                    Employee = employeeDto,
                    RedirectUrl = isAdmin ? "/admin" : "/dashboard"
                });
            }

            return BadRequest(new LoginResponseDto
            {
                Success = false,
                Message = "Invalid phone number or employee not found"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed for phone number: {PhoneNumber}", loginDto.PhoneNumber);
            return StatusCode(500, new LoginResponseDto
            {
                Success = false,
                Message = "Login failed due to server error"
            });
        }
    }

    [HttpPost("auth/logout")]
    public async Task<IActionResult> Logout()
    {
        try
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new { message = "Logged out successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Logout failed");
            return StatusCode(500, new { error = "Logout failed" });
        }
    }

    [HttpGet("auth/me")]
    public async Task<ActionResult<object>> GetCurrentUser()
    {
        if (!User.Identity?.IsAuthenticated == true)
        {
            return Unauthorized();
        }

        var employeeId = User.FindFirst("EmployeeId")?.Value;
        if (string.IsNullOrEmpty(employeeId))
        {
            return Unauthorized();
        }

        var employee = await _context.Employees.FindAsync(employeeId);
        if (employee == null)
        {
            return NotFound();
        }

        var employeeDto = MapToEmployeeDto(employee);
        var isAdmin = User.IsInRole("admin");

        return Ok(new
        {
            employee = employeeDto,
            isAdmin = isAdmin
        });
    }

    private static EmployeeDto MapToEmployeeDto(YourCFOApp.Shared.Models.Employee employee)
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