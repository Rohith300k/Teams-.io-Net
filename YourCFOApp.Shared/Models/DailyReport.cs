using System.ComponentModel.DataAnnotations;

namespace YourCFOApp.Shared.Models;

public class DailyReport
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    public string EmployeeId { get; set; } = string.Empty;
    
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    public int TotalHours { get; set; }
    
    [Required]
    public int TasksCompleted { get; set; }
    
    public string? AdditionalActivities { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
}