using Microsoft.AspNetCore.Mvc;
using YourCFOApp.Server.Data;

namespace YourCFOApp.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly AppDbContext _context;

    public TestController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }

    [HttpGet("db")]
    public IActionResult DatabaseTest()
    {
        try
        {
            var teamCount = _context.Teams.Count();
            var userCount = _context.Users.Count();
            var employeeCount = _context.Employees.Count();
            
            return Ok(new { 
                database = "connected", 
                teams = teamCount,
                users = userCount,
                employees = employeeCount,
                timestamp = DateTime.UtcNow 
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}