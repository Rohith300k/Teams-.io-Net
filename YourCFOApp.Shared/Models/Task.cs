using System.ComponentModel.DataAnnotations;

namespace YourCFOApp.Shared.Models;

public class Task
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    public string EmployeeId { get; set; } = string.Empty;
    
    public string? TodoId { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public string TaskGroup { get; set; } = "General";
    
    public string? SubGroup { get; set; }
    
    public string? SubSubGroup { get; set; }
    
    [Required]
    public string Status { get; set; } = "pending";
    
    public int? EstimatedHours { get; set; }
    
    public int? ActualHours { get; set; }
    
    public DateTime? DueDate { get; set; }
    
    [Required]
    public string Priority { get; set; } = "medium";
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? CompletedAt { get; set; }
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
    public Todo? Todo { get; set; }
    public ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<HiddenTask> HiddenTasks { get; set; } = new List<HiddenTask>();
}