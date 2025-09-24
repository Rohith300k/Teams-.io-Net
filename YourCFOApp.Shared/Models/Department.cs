using System.ComponentModel.DataAnnotations;

namespace YourCFOApp.Shared.Models;

public class Department
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public bool Active { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ICollection<Todo> Todos { get; set; } = new List<Todo>();
}