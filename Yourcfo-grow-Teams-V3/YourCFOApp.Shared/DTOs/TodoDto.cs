namespace YourCFOApp.Shared.DTOs;

public class TodoDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string? Subgroup { get; set; }
    public string? Description { get; set; }
    public string? EmployeeId { get; set; }
    public int? EstimatedHours { get; set; }
    public bool Active { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateTodoDto
{
    public string Name { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string? Subgroup { get; set; }
    public string? Description { get; set; }
    public string? EmployeeId { get; set; }
    public int? EstimatedHours { get; set; }
    public bool Active { get; set; } = true;
}

public class UpdateTodoDto
{
    public string? Name { get; set; }
    public string? Group { get; set; }
    public string? Subgroup { get; set; }
    public string? Description { get; set; }
    public string? EmployeeId { get; set; }
    public int? EstimatedHours { get; set; }
    public bool? Active { get; set; }
}