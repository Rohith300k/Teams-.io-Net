using System.ComponentModel.DataAnnotations;

namespace YourCFOApp.Shared.Models;

public class HiddenTask
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    public string EmployeeId { get; set; } = string.Empty;
    
    [Required]
    public string TaskId { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
    public Task Task { get; set; } = null!;
}