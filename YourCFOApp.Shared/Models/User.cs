using System.ComponentModel.DataAnnotations;

namespace YourCFOApp.Shared.Models;

public class User
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    public string Username { get; set; } = string.Empty;
    
    public string? Email { get; set; }
    
    [Required]
    public string Password { get; set; } = string.Empty;
    
    [Required]
    public string FullName { get; set; } = string.Empty;
    
    [Required]
    public string Role { get; set; } = "user";
    
    public string? TeamId { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public string? ProfilePhoto { get; set; }
    
    public string? Designation { get; set; }
    
    public bool OnboardingCompleted { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? LastLoginAt { get; set; }
    
    // Navigation properties
    public Team? Team { get; set; }
}