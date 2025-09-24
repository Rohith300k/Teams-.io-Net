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
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<TasksController> _logger;

    public TasksController(AppDbContext context, ILogger<TasksController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("tasks")]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasks([FromQuery] string? employeeId)
    {
        try
        {
            var currentEmployeeId = User.FindFirst("EmployeeId")?.Value;
            var isAdmin = User.IsInRole("admin");

            if (!isAdmin && string.IsNullOrEmpty(currentEmployeeId))
            {
                return Forbid("Access denied: admin or employee authentication required");
            }

            IQueryable<WorkTask> query = _context.Tasks
                .Include(t => t.Employee)
                .Include(t => t.Todo);

            if (isAdmin)
            {
                // Admins can access all tasks or filter by employee
                if (!string.IsNullOrEmpty(employeeId))
                {
                    query = query.Where(t => t.EmployeeId == employeeId);
                }
                // For admins, we could potentially filter hidden tasks, but for now return all
            }
            else
            {
                // Employees can only access their own tasks
                if (!string.IsNullOrEmpty(employeeId) && employeeId != currentEmployeeId)
                {
                    return Forbid("Access denied: can only view your own tasks");
                }
                query = query.Where(t => t.EmployeeId == currentEmployeeId);
            }

            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            var taskDtos = tasks.Select(MapToTaskDto).ToList();
            return Ok(taskDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch tasks");
            return StatusCode(500, new { error = "Failed to fetch tasks" });
        }
    }

    [HttpPost("tasks")]
    public async Task<ActionResult<TaskDto>> CreateTask([FromBody] CreateTaskDto createTaskDto)
    {
        try
        {
            var currentEmployeeId = User.FindFirst("EmployeeId")?.Value;
            var isAdmin = User.IsInRole("admin");

            if (!isAdmin && string.IsNullOrEmpty(currentEmployeeId))
            {
                return Forbid("Access denied: admin or employee authentication required");
            }

            // Admins can create tasks for any employee
            if (isAdmin)
            {
                // Verify the target employee exists
                var targetEmployee = await _context.Employees.FindAsync(createTaskDto.EmployeeId);
                if (targetEmployee == null)
                {
                    return BadRequest(new { error = "Target employee not found" });
                }
            }
            else
            {
                // Employees can only create tasks for themselves
                if (!string.IsNullOrEmpty(createTaskDto.EmployeeId) && createTaskDto.EmployeeId != currentEmployeeId)
                {
                    return Forbid("Access denied: can only create tasks for yourself");
                }
                // Set employeeId to authenticated employee
                createTaskDto.EmployeeId = currentEmployeeId!;
            }

            // Verify todo exists if provided
            if (!string.IsNullOrEmpty(createTaskDto.TodoId))
            {
                var todo = await _context.Todos.FindAsync(createTaskDto.TodoId);
                if (todo == null)
                {
                    return BadRequest(new { error = "Todo not found" });
                }
            }

            var task = new WorkTask
            {
                Id = Guid.NewGuid().ToString(),
                EmployeeId = createTaskDto.EmployeeId,
                TodoId = createTaskDto.TodoId,
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                TaskGroup = createTaskDto.TaskGroup,
                SubGroup = createTaskDto.SubGroup,
                SubSubGroup = createTaskDto.SubSubGroup,
                Status = createTaskDto.Status,
                EstimatedHours = createTaskDto.EstimatedHours,
                ActualHours = createTaskDto.ActualHours,
                DueDate = createTaskDto.DueDate,
                Priority = createTaskDto.Priority,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Reload with includes
            var createdTask = await _context.Tasks
                .Include(t => t.Employee)
                .Include(t => t.Todo)
                .FirstAsync(t => t.Id == task.Id);

            var taskDto = MapToTaskDto(createdTask);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, taskDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create task");
            return StatusCode(500, new { error = "Failed to create task" });
        }
    }

    [HttpGet("tasks/{id}")]
    public async Task<ActionResult<TaskDto>> GetTask(string id)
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

            var currentEmployeeId = User.FindFirst("EmployeeId")?.Value;
            var isAdmin = User.IsInRole("admin");

            // Check access permissions
            if (!isAdmin && task.EmployeeId != currentEmployeeId)
            {
                return Forbid("Access denied: can only view your own tasks");
            }

            var taskDto = MapToTaskDto(task);
            return Ok(taskDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch task {TaskId}", id);
            return StatusCode(500, new { error = "Failed to fetch task" });
        }
    }

    [HttpPut("tasks/{id}")]
    public async Task<ActionResult<TaskDto>> UpdateTask(string id, [FromBody] UpdateTaskDto updateTaskDto)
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

            var currentEmployeeId = User.FindFirst("EmployeeId")?.Value;
            var isAdmin = User.IsInRole("admin");

            // Check access permissions
            if (!isAdmin && task.EmployeeId != currentEmployeeId)
            {
                return Forbid("Access denied: can only update your own tasks");
            }

            // Update properties
            if (!string.IsNullOrEmpty(updateTaskDto.Title))
                task.Title = updateTaskDto.Title;
            if (updateTaskDto.Description != null)
                task.Description = updateTaskDto.Description;
            if (!string.IsNullOrEmpty(updateTaskDto.TaskGroup))
                task.TaskGroup = updateTaskDto.TaskGroup;
            if (updateTaskDto.SubGroup != null)
                task.SubGroup = updateTaskDto.SubGroup;
            if (updateTaskDto.SubSubGroup != null)
                task.SubSubGroup = updateTaskDto.SubSubGroup;
            if (!string.IsNullOrEmpty(updateTaskDto.Status))
            {
                task.Status = updateTaskDto.Status;
                // Set completed timestamp if status is completed
                if (updateTaskDto.Status == "completed" && task.CompletedAt == null)
                {
                    task.CompletedAt = DateTime.UtcNow;
                }
                else if (updateTaskDto.Status != "completed")
                {
                    task.CompletedAt = null;
                }
            }
            if (updateTaskDto.EstimatedHours.HasValue)
                task.EstimatedHours = updateTaskDto.EstimatedHours;
            if (updateTaskDto.ActualHours.HasValue)
                task.ActualHours = updateTaskDto.ActualHours;
            if (updateTaskDto.DueDate.HasValue)
                task.DueDate = updateTaskDto.DueDate;
            if (!string.IsNullOrEmpty(updateTaskDto.Priority))
                task.Priority = updateTaskDto.Priority;
            if (updateTaskDto.CompletedAt.HasValue)
                task.CompletedAt = updateTaskDto.CompletedAt;

            // Only admins can reassign tasks to different employees
            if (isAdmin && !string.IsNullOrEmpty(updateTaskDto.EmployeeId))
            {
                var targetEmployee = await _context.Employees.FindAsync(updateTaskDto.EmployeeId);
                if (targetEmployee == null)
                {
                    return BadRequest(new { error = "Target employee not found" });
                }
                task.EmployeeId = updateTaskDto.EmployeeId;
            }

            // Update todo assignment if provided
            if (updateTaskDto.TodoId != null)
            {
                if (!string.IsNullOrEmpty(updateTaskDto.TodoId))
                {
                    var todo = await _context.Todos.FindAsync(updateTaskDto.TodoId);
                    if (todo == null)
                    {
                        return BadRequest(new { error = "Todo not found" });
                    }
                }
                task.TodoId = updateTaskDto.TodoId;
            }

            await _context.SaveChangesAsync();

            // Reload with updated includes
            task = await _context.Tasks
                .Include(t => t.Employee)
                .Include(t => t.Todo)
                .FirstAsync(t => t.Id == id);

            var taskDto = MapToTaskDto(task);
            return Ok(taskDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update task {TaskId}", id);
            return StatusCode(500, new { error = "Failed to update task" });
        }
    }

    [HttpDelete("tasks/{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteTask(string id)
    {
        try
        {
            var task = await _context.Tasks.FindAsync(id);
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
            _logger.LogError(ex, "Failed to delete task {TaskId}", id);
            return StatusCode(500, new { error = "Failed to delete task" });
        }
    }

    private static TaskDto MapToTaskDto(Task task)
    {
        return new TaskDto
        {
            Id = task.Id,
            EmployeeId = task.EmployeeId,
            TodoId = task.TodoId,
            Title = task.Title,
            Description = task.Description,
            TaskGroup = task.TaskGroup,
            SubGroup = task.SubGroup,
            SubSubGroup = task.SubSubGroup,
            Status = task.Status,
            EstimatedHours = task.EstimatedHours,
            ActualHours = task.ActualHours,
            DueDate = task.DueDate,
            Priority = task.Priority,
            CreatedAt = task.CreatedAt,
            CompletedAt = task.CompletedAt,
            Employee = task.Employee != null ? new EmployeeDto
            {
                Id = task.Employee.Id,
                Name = task.Employee.Name,
                PhoneNumber = task.Employee.PhoneNumber,
                Department = task.Employee.Department,
                IsActive = task.Employee.IsActive,
                TelegramChatId = task.Employee.TelegramChatId,
                TelegramUsername = task.Employee.TelegramUsername,
                ProfilePhoto = task.Employee.ProfilePhoto,
                MobileNumber = task.Employee.MobileNumber,
                OutlookEmail = task.Employee.OutlookEmail,
                WhatsappNumber = task.Employee.WhatsappNumber,
                Designation = task.Employee.Designation,
                ManagerId = task.Employee.ManagerId,
                OnboardingCompleted = task.Employee.OnboardingCompleted,
                CreatedAt = task.Employee.CreatedAt
            } : null,
            Todo = task.Todo != null ? new TodoDto
            {
                Id = task.Todo.Id,
                Name = task.Todo.Name,
                Department = task.Todo.Department,
                Group = task.Todo.Group,
                Subgroup = task.Todo.Subgroup,
                Description = task.Todo.Description,
                EmployeeId = task.Todo.EmployeeId,
                EstimatedHours = task.Todo.EstimatedHours,
                Active = task.Todo.Active,
                CreatedAt = task.Todo.CreatedAt
            } : null
        };
    }
}