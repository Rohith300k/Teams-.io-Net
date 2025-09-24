using System.ComponentModel.DataAnnotations;

namespace YourCFOApp.Shared.Models;

public class Employee
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public string PhoneNumber { get; set; } = string.Empty;
    
    [Required]
    public string Department { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
    
    // Messaging fields
    public string? TelegramChatId { get; set; }
    public string? TelegramUsername { get; set; }
    
    // Profile fields
    public string? ProfilePhoto { get; set; }
    public string? MobileNumber { get; set; }
    public string? OutlookEmail { get; set; }
    public string? WhatsappNumber { get; set; }
    public string? Designation { get; set; }
    public string? ManagerId { get; set; }
    
    public bool OnboardingCompleted { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Employee? Manager { get; set; }
    public ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
    public ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public ICollection<DailyReport> DailyReports { get; set; } = new List<DailyReport>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<HiddenTodo> HiddenTodos { get; set; } = new List<HiddenTodo>();
    public ICollection<HiddenTask> HiddenTasks { get; set; } = new List<HiddenTask>();
}