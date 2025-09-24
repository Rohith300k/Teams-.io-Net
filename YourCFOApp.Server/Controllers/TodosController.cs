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
public class TodosController : ControllerBase
{
    private readonly AppDbContext _context;

    public TodosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetTodos([FromQuery] string? department = null)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUserDept = User.FindFirst("Department")?.Value;
            var isAdmin = User.IsInRole("admin");

            var query = _context.Todos.AsQueryable();

            // Filter by department
            if (!string.IsNullOrEmpty(department))
            {
                query = query.Where(t => t.Department == department);
            }
            else if (!isAdmin && !string.IsNullOrEmpty(currentUserDept))
            {
                // Non-admin users see todos from their department
                query = query.Where(t => t.Department == currentUserDept);
            }

            // Filter out hidden todos for the current employee
            if (!string.IsNullOrEmpty(currentUserId))
            {
                var hiddenTodoIds = await _context.HiddenTodos
                    .Where(ht => ht.EmployeeId == currentUserId)
                    .Select(ht => ht.TodoId)
                    .ToListAsync();

                if (hiddenTodoIds.Any())
                {
                    query = query.Where(t => !hiddenTodoIds.Contains(t.Id));
                }
            }

            var todos = await query
                .Where(t => t.Active)
                .Include(t => t.Employee)
                .Select(t => new
                {
                    id = t.Id,
                    name = t.Name,
                    department = t.Department,
                    group = t.Group,
                    subgroup = t.Subgroup,
                    description = t.Description,
                    estimatedHours = t.EstimatedHours,
                    active = t.Active,
                    createdAt = t.CreatedAt,
                    employeeId = t.EmployeeId,
                    employee = t.Employee != null ? new { id = t.Employee.Id, name = t.Employee.Name } : null
                })
                .OrderByDescending(t => t.createdAt)
                .ToListAsync();

            return Ok(todos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to fetch todos" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTodo(string id)
    {
        try
        {
            var todo = await _context.Todos
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (todo == null)
            {
                return NotFound(new { error = "Todo not found" });
            }

            return Ok(todo);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to fetch todo" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateTodo([FromBody] CreateTodoRequest request)
    {
        try
        {
            var currentUserDept = User.FindFirst("Department")?.Value;
            var isAdmin = User.IsInRole("admin");

            // Auto-fill department from user session for non-admin users
            var department = isAdmin ? request.Department : currentUserDept;

            if (string.IsNullOrEmpty(department))
            {
                return BadRequest(new { error = "Department is required" });
            }

            // Verify employee exists if provided
            if (!string.IsNullOrEmpty(request.EmployeeId))
            {
                var employeeExists = await _context.Employees
                    .AnyAsync(e => e.Id == request.EmployeeId);

                if (!employeeExists)
                {
                    return BadRequest(new { error = "Employee not found" });
                }
            }

            var todo = new Todo
            {
                Id = Guid.NewGuid().ToString(),
                Name = request.Name,
                Department = department,
                Group = request.Group,
                Subgroup = request.Subgroup,
                Description = request.Description,
                EmployeeId = request.EmployeeId,
                EstimatedHours = request.EstimatedHours,
                Active = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();

            // Return the created todo with related data
            var createdTodo = await _context.Todos
                .Include(t => t.Employee)
                .FirstAsync(t => t.Id == todo.Id);

            return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, createdTodo);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to create todo" });
        }
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> UpdateTodo(string id, [FromBody] UpdateTodoRequest request)
    {
        try
        {
            var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id);

            if (todo == null)
            {
                return NotFound(new { error = "Todo not found" });
            }

            // Update only provided fields
            if (!string.IsNullOrEmpty(request.Name))
                todo.Name = request.Name;
            if (!string.IsNullOrEmpty(request.Department))
                todo.Department = request.Department;
            if (!string.IsNullOrEmpty(request.Group))
                todo.Group = request.Group;
            if (!string.IsNullOrEmpty(request.Subgroup))
                todo.Subgroup = request.Subgroup;
            if (!string.IsNullOrEmpty(request.Description))
                todo.Description = request.Description;
            if (request.EstimatedHours.HasValue)
                todo.EstimatedHours = request.EstimatedHours;
            if (!string.IsNullOrEmpty(request.EmployeeId))
                todo.EmployeeId = request.EmployeeId;
            if (request.Active.HasValue)
                todo.Active = request.Active.Value;

            await _context.SaveChangesAsync();

            return Ok(todo);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to update todo" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteTodo(string id)
    {
        try
        {
            var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id);

            if (todo == null)
            {
                return NotFound(new { error = "Todo not found" });
            }

            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Todo deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to delete todo" });
        }
    }

    // Todo hiding/unhiding functionality for employees
    [HttpPost("{id}/hide")]
    public async Task<IActionResult> HideTodo(string id)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized();
            }

            // Check if todo exists
            var todoExists = await _context.Todos.AnyAsync(t => t.Id == id);
            if (!todoExists)
            {
                return NotFound(new { error = "Todo not found" });
            }

            // Check if already hidden
            var existingHidden = await _context.HiddenTodos
                .FirstOrDefaultAsync(ht => ht.EmployeeId == currentUserId && ht.TodoId == id);

            if (existingHidden != null)
            {
                return BadRequest(new { error = "Todo is already hidden" });
            }

            var hiddenTodo = new HiddenTodo
            {
                Id = Guid.NewGuid().ToString(),
                EmployeeId = currentUserId,
                TodoId = id,
                CreatedAt = DateTime.UtcNow
            };

            _context.HiddenTodos.Add(hiddenTodo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Todo hidden successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to hide todo" });
        }
    }

    [HttpPost("{id}/unhide")]
    public async Task<IActionResult> UnhideTodo(string id)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized();
            }

            var hiddenTodo = await _context.HiddenTodos
                .FirstOrDefaultAsync(ht => ht.EmployeeId == currentUserId && ht.TodoId == id);

            if (hiddenTodo == null)
            {
                return NotFound(new { error = "Hidden todo not found" });
            }

            _context.HiddenTodos.Remove(hiddenTodo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Todo unhidden successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to unhide todo" });
        }
    }

    [HttpGet("hidden")]
    public async Task<IActionResult> GetHiddenTodos()
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized();
            }

            var hiddenTodos = await _context.HiddenTodos
                .Where(ht => ht.EmployeeId == currentUserId)
                .Include(ht => ht.Todo)
                .ThenInclude(t => t!.Employee)
                .Select(ht => new
                {
                    id = ht.Id,
                    hiddenAt = ht.CreatedAt,
                    todo = new
                    {
                        id = ht.Todo.Id,
                        name = ht.Todo.Name,
                        department = ht.Todo.Department,
                        group = ht.Todo.Group,
                        subgroup = ht.Todo.Subgroup,
                        description = ht.Todo.Description,
                        estimatedHours = ht.Todo.EstimatedHours,
                        employee = ht.Todo.Employee != null ? new { id = ht.Todo.Employee.Id, name = ht.Todo.Employee.Name } : null
                    }
                })
                .ToListAsync();

            return Ok(hiddenTodos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to fetch hidden todos" });
        }
    }

    // Admin routes
    [HttpGet("admin")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> GetAllTodosAdmin([FromQuery] string? department = null)
    {
        try
        {
            var query = _context.Todos.AsQueryable();

            if (!string.IsNullOrEmpty(department))
            {
                query = query.Where(t => t.Department == department);
            }

            var todos = await query
                .Include(t => t.Employee)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return Ok(todos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to fetch todos" });
        }
    }
}

public class CreateTodoRequest
{
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string? Subgroup { get; set; }
    public string? Description { get; set; }
    public string? EmployeeId { get; set; }
    public int? EstimatedHours { get; set; }
}

public class UpdateTodoRequest
{
    public string? Name { get; set; }
    public string? Department { get; set; }
    public string? Group { get; set; }
    public string? Subgroup { get; set; }
    public string? Description { get; set; }
    public string? EmployeeId { get; set; }
    public int? EstimatedHours { get; set; }
    public bool? Active { get; set; }
}