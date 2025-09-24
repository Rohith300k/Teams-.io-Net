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
public class TodosController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<TodosController> _logger;

    public TodosController(AppDbContext context, ILogger<TodosController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("todos")]
    public async Task<ActionResult<IEnumerable<TodoDto>>> GetTodos([FromQuery] string? department)
    {
        try
        {
            var currentEmployeeId = User.FindFirst("EmployeeId")?.Value;
            var isAdmin = User.IsInRole("admin");
            var currentDepartment = User.FindFirst("Department")?.Value;

            if (!isAdmin && string.IsNullOrEmpty(currentEmployeeId))
            {
                return Forbid("Access denied: admin or employee authentication required");
            }

            IQueryable<Todo> query = _context.Todos.Where(t => t.Active);

            if (isAdmin)
            {
                // Admins can see all todos or filter by department
                if (!string.IsNullOrEmpty(department))
                {
                    query = query.Where(t => t.Department == department);
                }
            }
            else
            {
                // Employees can only see todos from their department
                var filterDepartment = !string.IsNullOrEmpty(department) ? department : currentDepartment;
                if (!string.IsNullOrEmpty(filterDepartment))
                {
                    query = query.Where(t => t.Department == filterDepartment);
                }
                
                // Filter out hidden todos for this employee
                if (!string.IsNullOrEmpty(currentEmployeeId))
                {
                    var hiddenTodoIds = await _context.HiddenTodos
                        .Where(ht => ht.EmployeeId == currentEmployeeId)
                        .Select(ht => ht.TodoId)
                        .ToListAsync();
                    
                    query = query.Where(t => !hiddenTodoIds.Contains(t.Id));
                }
            }

            var todos = await query
                .OrderBy(t => t.Group)
                .ThenBy(t => t.Subgroup)
                .ThenBy(t => t.Name)
                .ToListAsync();

            var todoDtos = todos.Select(MapToTodoDto).ToList();
            return Ok(todoDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch todos");
            return StatusCode(500, new { error = "Failed to fetch todos" });
        }
    }

    [HttpGet("admin/todos")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<IEnumerable<TodoDto>>> GetAllTodos()
    {
        try
        {
            var todos = await _context.Todos
                .OrderBy(t => t.Department)
                .ThenBy(t => t.Group)
                .ThenBy(t => t.Subgroup)
                .ThenBy(t => t.Name)
                .ToListAsync();

            var todoDtos = todos.Select(MapToTodoDto).ToList();
            return Ok(todoDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch todos");
            return StatusCode(500, new { error = "Failed to fetch todos" });
        }
    }

    [HttpGet("todos/{id}")]
    public async Task<ActionResult<TodoDto>> GetTodo(string id)
    {
        try
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null)
            {
                return NotFound(new { error = "Todo not found" });
            }

            var currentEmployeeId = User.FindFirst("EmployeeId")?.Value;
            var isAdmin = User.IsInRole("admin");
            var currentDepartment = User.FindFirst("Department")?.Value;

            // Check access permissions
            if (!isAdmin && todo.Department != currentDepartment)
            {
                return Forbid("Access denied: can only view todos from your department");
            }

            var todoDto = MapToTodoDto(todo);
            return Ok(todoDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch todo {TodoId}", id);
            return StatusCode(500, new { error = "Failed to fetch todo" });
        }
    }

    [HttpPost("todos")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<TodoDto>> CreateTodo([FromBody] CreateTodoDto createTodoDto)
    {
        try
        {
            // Verify employee exists if specified
            if (!string.IsNullOrEmpty(createTodoDto.EmployeeId))
            {
                var employee = await _context.Employees.FindAsync(createTodoDto.EmployeeId);
                if (employee == null)
                {
                    return BadRequest(new { error = "Employee not found" });
                }
            }

            // Auto-fill department from current user session
            var currentDepartment = User.FindFirst("Department")?.Value;
            var department = !string.IsNullOrEmpty(currentDepartment) ? currentDepartment : "General";

            var todo = new Todo
            {
                Id = Guid.NewGuid().ToString(),
                Name = createTodoDto.Name,
                Department = department,
                Group = createTodoDto.Group,
                Subgroup = createTodoDto.Subgroup,
                Description = createTodoDto.Description,
                EmployeeId = createTodoDto.EmployeeId,
                EstimatedHours = createTodoDto.EstimatedHours,
                Active = createTodoDto.Active,
                CreatedAt = DateTime.UtcNow
            };

            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();

            var todoDto = MapToTodoDto(todo);
            return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, todoDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create todo");
            return StatusCode(500, new { error = "Failed to create todo" });
        }
    }

    [HttpPut("todos/{id}")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<TodoDto>> UpdateTodo(string id, [FromBody] UpdateTodoDto updateTodoDto)
    {
        try
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null)
            {
                return NotFound(new { error = "Todo not found" });
            }

            // Verify employee exists if changing assignment
            if (updateTodoDto.EmployeeId != null && !string.IsNullOrEmpty(updateTodoDto.EmployeeId))
            {
                var employee = await _context.Employees.FindAsync(updateTodoDto.EmployeeId);
                if (employee == null)
                {
                    return BadRequest(new { error = "Employee not found" });
                }
            }

            // Update properties
            if (!string.IsNullOrEmpty(updateTodoDto.Name))
                todo.Name = updateTodoDto.Name;
            if (!string.IsNullOrEmpty(updateTodoDto.Group))
                todo.Group = updateTodoDto.Group;
            if (updateTodoDto.Subgroup != null)
                todo.Subgroup = updateTodoDto.Subgroup;
            if (updateTodoDto.Description != null)
                todo.Description = updateTodoDto.Description;
            if (updateTodoDto.EmployeeId != null)
                todo.EmployeeId = updateTodoDto.EmployeeId;
            if (updateTodoDto.EstimatedHours.HasValue)
                todo.EstimatedHours = updateTodoDto.EstimatedHours;
            if (updateTodoDto.Active.HasValue)
                todo.Active = updateTodoDto.Active.Value;

            await _context.SaveChangesAsync();

            var todoDto = MapToTodoDto(todo);
            return Ok(todoDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update todo {TodoId}", id);
            return StatusCode(500, new { error = "Failed to update todo" });
        }
    }

    [HttpPost("todos/{id}/hide")]
    public async Task<IActionResult> HideTodo(string id)
    {
        try
        {
            var currentEmployeeId = User.FindFirst("EmployeeId")?.Value;
            if (string.IsNullOrEmpty(currentEmployeeId))
            {
                return Forbid("Employee authentication required");
            }

            var todo = await _context.Todos.FindAsync(id);
            if (todo == null)
            {
                return NotFound(new { error = "Todo not found" });
            }

            // Check if already hidden
            var existingHidden = await _context.HiddenTodos
                .FirstOrDefaultAsync(ht => ht.EmployeeId == currentEmployeeId && ht.TodoId == id);

            if (existingHidden != null)
            {
                return BadRequest(new { error = "Todo is already hidden" });
            }

            var hiddenTodo = new HiddenTodo
            {
                Id = Guid.NewGuid().ToString(),
                EmployeeId = currentEmployeeId,
                TodoId = id,
                CreatedAt = DateTime.UtcNow
            };

            _context.HiddenTodos.Add(hiddenTodo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Todo hidden successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to hide todo {TodoId}", id);
            return StatusCode(500, new { error = "Failed to hide todo" });
        }
    }

    [HttpPost("todos/{id}/unhide")]
    public async Task<IActionResult> UnhideTodo(string id)
    {
        try
        {
            var currentEmployeeId = User.FindFirst("EmployeeId")?.Value;
            if (string.IsNullOrEmpty(currentEmployeeId))
            {
                return Forbid("Employee authentication required");
            }

            var hiddenTodo = await _context.HiddenTodos
                .FirstOrDefaultAsync(ht => ht.EmployeeId == currentEmployeeId && ht.TodoId == id);

            if (hiddenTodo == null)
            {
                return BadRequest(new { error = "Todo is not hidden" });
            }

            _context.HiddenTodos.Remove(hiddenTodo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Todo unhidden successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to unhide todo {TodoId}", id);
            return StatusCode(500, new { error = "Failed to unhide todo" });
        }
    }

    private static TodoDto MapToTodoDto(Todo todo)
    {
        return new TodoDto
        {
            Id = todo.Id,
            Name = todo.Name,
            Department = todo.Department,
            Group = todo.Group,
            Subgroup = todo.Subgroup,
            Description = todo.Description,
            EmployeeId = todo.EmployeeId,
            EstimatedHours = todo.EstimatedHours,
            Active = todo.Active,
            CreatedAt = todo.CreatedAt
        };
    }
}