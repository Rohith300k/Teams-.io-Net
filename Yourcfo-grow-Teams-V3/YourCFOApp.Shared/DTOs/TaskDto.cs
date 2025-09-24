namespace YourCFOApp.Shared.DTOs;

public class TaskDto
{
    public string Id { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string? TodoId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TaskGroup { get; set; } = "General";
    public string? SubGroup { get; set; }
    public string? SubSubGroup { get; set; }
    public string Status { get; set; } = "pending";
    public int? EstimatedHours { get; set; }
    public int? ActualHours { get; set; }
    public DateTime? DueDate { get; set; }
    public string Priority { get; set; } = "medium";
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    // Related data
    public EmployeeDto? Employee { get; set; }
    public TodoDto? Todo { get; set; }
}

public class CreateTaskDto
{
    public string EmployeeId { get; set; } = string.Empty;
    public string? TodoId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TaskGroup { get; set; } = "General";
    public string? SubGroup { get; set; }
    public string? SubSubGroup { get; set; }
    public string Status { get; set; } = "pending";
    public int? EstimatedHours { get; set; }
    public int? ActualHours { get; set; }
    public DateTime? DueDate { get; set; }
    public string Priority { get; set; } = "medium";
}

public class UpdateTaskDto
{
    public string? EmployeeId { get; set; }
    public string? TodoId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? TaskGroup { get; set; }
    public string? SubGroup { get; set; }
    public string? SubSubGroup { get; set; }
    public string? Status { get; set; }
    public int? EstimatedHours { get; set; }
    public int? ActualHours { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Priority { get; set; }
    public DateTime? CompletedAt { get; set; }
}