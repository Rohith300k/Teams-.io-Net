using System.ComponentModel.DataAnnotations;

namespace YourCFOApp.Shared.Models;

public class TimeEntry
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    public string EmployeeId { get; set; } = string.Empty;
    
    public string? TaskId { get; set; }
    
    public string? TodoId { get; set; }
    
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    public double Hours { get; set; }
    
    public string? Description { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
    public Task? Task { get; set; }
    public Todo? Todo { get; set; }
}