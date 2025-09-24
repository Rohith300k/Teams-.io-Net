namespace YourCFOApp.Shared.DTOs;

public class TimeEntryDto
{
    public string Id { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string? TaskId { get; set; }
    public string? TodoId { get; set; }
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Related data
    public EmployeeDto? Employee { get; set; }
    public TaskDto? Task { get; set; }
    public TodoDto? Todo { get; set; }
}

public class CreateTimeEntryDto
{
    public string EmployeeId { get; set; } = string.Empty;
    public string? TaskId { get; set; }
    public string? TodoId { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow.Date;
    public decimal Hours { get; set; }
    public string? Description { get; set; }
}

public class UpdateTimeEntryDto
{
    public string? EmployeeId { get; set; }
    public string? TaskId { get; set; }
    public string? TodoId { get; set; }
    public DateTime? Date { get; set; }
    public decimal? Hours { get; set; }
    public string? Description { get; set; }
}