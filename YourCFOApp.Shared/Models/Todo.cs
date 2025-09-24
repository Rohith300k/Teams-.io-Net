using System.ComponentModel.DataAnnotations;

namespace YourCFOApp.Shared.Models;

public class Todo
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public string Department { get; set; } = string.Empty;
    
    [Required]
    public string Group { get; set; } = string.Empty;
    
    public string? Subgroup { get; set; }
    
    public string? Description { get; set; }
    
    public string? EmployeeId { get; set; }
    
    public int? EstimatedHours { get; set; }
    
    public bool Active { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Employee? Employee { get; set; }
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
    public ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public ICollection<HiddenTodo> HiddenTodos { get; set; } = new List<HiddenTodo>();
}