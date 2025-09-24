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
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;

    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetTasks([FromQuery] string? employeeId = null)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("admin");

            var query = _context.Tasks
                .Include(t => t.Employee)
                .Include(t => t.Todo)
                .AsQueryable();

            // Filter by employee if specified and user has permission
            if (!string.IsNullOrEmpty(employeeId))
            {
                if (!isAdmin && currentUserId != employeeId)
                {
                    return Forbid("Access denied: can only view your own tasks");
                }
                query = query.Where(t => t.EmployeeId == employeeId);
            }
            else if (!isAdmin)
            {
                // Non-admin users can only see their own tasks
                query = query.Where(t => t.EmployeeId == currentUserId);
            }

            var tasks = await query
                .Select(t => new
                {
                    id = t.Id,
                    title = t.Title,
                    description = t.Description,
                    taskGroup = t.TaskGroup,
                    subGroup = t.SubGroup,
                    subSubGroup = t.SubSubGroup,
                    status = t.Status,
                    priority = t.Priority,
                    estimatedHours = t.EstimatedHours,
                    actualHours = t.ActualHours,
                    dueDate = t.DueDate,
                    createdAt = t.CreatedAt,
                    completedAt = t.CompletedAt,
                    employeeId = t.EmployeeId,
                    employee = new { id = t.Employee.Id, name = t.Employee.Name },
                    todoId = t.TodoId,
                    todo = t.Todo != null ? new { id = t.Todo.Id, name = t.Todo.Name, group = t.Todo.Group } : null
                })
                .OrderByDescending(t => t.createdAt)
                .ToListAsync();

            return Ok(tasks);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to fetch tasks" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTask(string id)
    {
        try
        {
            var task = await _context.Tasks
                .Include(t => t.Employee)
                .Include(t => t.Todo)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound(new { error = "Task not found" });
            }

            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("admin");

            // Check access permissions
            if (!isAdmin && task.EmployeeId != currentUserId)
            {
                return Forbid("Access denied: can only view your own tasks");
            }

            return Ok(task);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to fetch task" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("admin");

            // Admin can create tasks for any employee, employees can only create tasks for themselves
            if (!isAdmin && request.EmployeeId != currentUserId)
            {
                return Forbid("Access denied: can only create tasks for yourself");
            }

            // Verify the employee exists
            var employeeExists = await _context.Employees
                .AnyAsync(e => e.Id == request.EmployeeId);

            if (!employeeExists)
            {
                return BadRequest(new { error = "Employee not found" });
            }

            // Verify todo exists if provided
            if (!string.IsNullOrEmpty(request.TodoId))
            {
                var todoExists = await _context.Todos
                    .AnyAsync(t => t.Id == request.TodoId);

                if (!todoExists)
                {
                    return BadRequest(new { error = "Todo not found" });
                }
            }

            var task = new YourCFOApp.Shared.Models.Task
            {
                Id = Guid.NewGuid().ToString(),
                Title = request.Title,
                Description = request.Description,
                TaskGroup = request.TaskGroup ?? "General",
                SubGroup = request.SubGroup,
                SubSubGroup = request.SubSubGroup,
                Status = request.Status ?? "pending",
                Priority = request.Priority ?? "medium",
                EstimatedHours = request.EstimatedHours,
                DueDate = request.DueDate,
                EmployeeId = request.EmployeeId,
                TodoId = request.TodoId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Return the created task with related data
            var createdTask = await _context.Tasks
                .Include(t => t.Employee)
                .Include(t => t.Todo)
                .FirstAsync(t => t.Id == task.Id);

            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, createdTask);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to create task" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(string id, [FromBody] UpdateTaskRequest request)
    {
        try
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound(new { error = "Task not found" });
            }

            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("admin");

            // Check access permissions
            if (!isAdmin && task.EmployeeId != currentUserId)
            {
                return Forbid("Access denied: can only update your own tasks");
            }

            // Update task properties
            task.Title = request.Title ?? task.Title;
            task.Description = request.Description ?? task.Description;
            task.TaskGroup = request.TaskGroup ?? task.TaskGroup;
            task.SubGroup = request.SubGroup ?? task.SubGroup;
            task.SubSubGroup = request.SubSubGroup ?? task.SubSubGroup;
            task.Status = request.Status ?? task.Status;
            task.Priority = request.Priority ?? task.Priority;
            task.EstimatedHours = request.EstimatedHours ?? task.EstimatedHours;
            task.ActualHours = request.ActualHours ?? task.ActualHours;
            task.DueDate = request.DueDate ?? task.DueDate;

            // Set completion time if status changed to completed
            if (request.Status == "completed" && task.CompletedAt == null)
            {
                task.CompletedAt = DateTime.UtcNow;
            }
            else if (request.Status != "completed")
            {
                task.CompletedAt = null;
            }

            await _context.SaveChangesAsync();

            return Ok(task);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to update task" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteTask(string id)
    {
        try
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound(new { error = "Task not found" });
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Task deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to delete task" });
        }
    }
}

public class CreateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? TaskGroup { get; set; }
    public string? SubGroup { get; set; }
    public string? SubSubGroup { get; set; }
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public int? EstimatedHours { get; set; }
    public DateTime? DueDate { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string? TodoId { get; set; }
}

public class UpdateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? TaskGroup { get; set; }
    public string? SubGroup { get; set; }
    public string? SubSubGroup { get; set; }
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public int? EstimatedHours { get; set; }
    public int? ActualHours { get; set; }
    public DateTime? DueDate { get; set; }
}